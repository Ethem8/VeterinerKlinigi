using VeterinerKlinigi.Business.Abstract;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.DataAccess.Abstract;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Business.Concrete
{
    /// <summary>
    /// Muayene ve reçete. Reçeteli kayıtta ilaçlar stoktan düşülür ve (varsa) randevu
    /// "Tamamlandı" yapılır; hepsi tek transaction'da kaydedilir.
    /// Not: Repository'lerin hepsi aynı DbContext'i paylaşmalıdır (ServisFabrikasi böyle oluşturur).
    /// </summary>
    public class MuayeneServisi : ServisTemeli<Muayene>, IMuayeneServisi
    {
        private readonly IMuayeneRepository _muayeneRepository;
        private readonly IHayvanRepository _hayvanRepository;
        private readonly IRepository<Veteriner> _veterinerRepository;
        private readonly IIlacRepository _ilacRepository;
        private readonly IRandevuRepository _randevuRepository;

        public MuayeneServisi(IMuayeneRepository muayeneRepository, IHayvanRepository hayvanRepository,
                              IRepository<Veteriner> veterinerRepository, IIlacRepository ilacRepository,
                              IRandevuRepository randevuRepository)
            : base(muayeneRepository)
        {
            _muayeneRepository = muayeneRepository;
            _hayvanRepository = hayvanRepository ?? throw new ArgumentNullException(nameof(hayvanRepository));
            _veterinerRepository = veterinerRepository ?? throw new ArgumentNullException(nameof(veterinerRepository));
            _ilacRepository = ilacRepository ?? throw new ArgumentNullException(nameof(ilacRepository));
            _randevuRepository = randevuRepository ?? throw new ArgumentNullException(nameof(randevuRepository));
        }

        protected override string KayitAdi
        {
            get { return "Muayene"; }
        }

        protected override string EklemeKurallari(Muayene muayene)
        {
            if (!_hayvanRepository.VarMi(h => h.Id == muayene.HayvanId))
            {
                return "Muayene için bir hasta seçin.";
            }
            if (!_veterinerRepository.VarMi(v => v.Id == muayene.VeterinerId))
            {
                return "Muayeneyi yapan veterineri seçin.";
            }
            if (string.IsNullOrWhiteSpace(muayene.Sikayet))
            {
                return "Şikayet (geliş nedeni) boş olamaz.";
            }
            if (muayene.Tarih > DateTime.Now.AddMinutes(5))
            {
                return "Muayene tarihi ileri bir zaman olamaz.";
            }
            return null;
        }

        /// <summary>Reçeteli muayene silinemez: ilaçlar stoktan düşülmüştür, kayıt geçmiş olarak kalır.</summary>
        protected override string SilmeKurallari(Muayene muayene)
        {
            if (_muayeneRepository.DetayliGetir(muayene.Id)?.ReceteKalemleri.Any() == true)
            {
                return "Reçete yazılmış muayene silinemez (ilaçlar stoktan düşüldü).";
            }
            return null;
        }

        /// <summary>
        /// Randevudan açılmış muayene silinirse randevu tekrar "Geldi" olur ve bağ çözülür;
        /// böylece aynı randevu için yeni (doğru) muayene girilebilir.
        /// </summary>
        protected override void SilmeHazirligi(Muayene muayene)
        {
            if (muayene.RandevuId.HasValue)
            {
                Randevu randevu = _randevuRepository.GetirId(muayene.RandevuId.Value);
                if (randevu != null && randevu.Durum == RandevuDurumu.Tamamlandi)
                {
                    randevu.Durum = RandevuDurumu.Geldi;
                }
                muayene.RandevuId = null;
            }
        }

        /// <summary>Geri alınan muayenenin tarihi geçmişte olabilir; sadece hasta/veteriner/şikayet kontrol edilir.</summary>
        protected override string GeriYuklemeKurallari(Muayene muayene)
        {
            if (!_hayvanRepository.VarMi(h => h.Id == muayene.HayvanId))
            {
                return "Muayenenin hastası silinmiş; önce hastayı geri almalısınız.";
            }
            return null;
        }

        public IslemSonucu<List<Muayene>> SilinenleriListele(DateTime baslangic, DateTime bitis)
        {
            return CalistirVeri(() => IslemSonucu<List<Muayene>>.Basari(
                _muayeneRepository.SilinenleriListele(baslangic, bitis), ""));
        }

        public IslemSonucu ReceteIleKaydet(Muayene muayene)
        {
            return Calistir(() =>
            {
                if (muayene == null)
                {
                    return IslemSonucu.Hata("Muayene bilgisi boş.");
                }

                string hata = EklemeKurallari(muayene);
                if (hata != null)
                {
                    return IslemSonucu.Hata(hata);
                }

                if (muayene.RandevuId.HasValue)
                {
                    Randevu randevu = _randevuRepository.GetirId(muayene.RandevuId.Value);
                    if (randevu == null || randevu.HayvanId != muayene.HayvanId)
                    {
                        return IslemSonucu.Hata("Seçilen randevu bu hastaya ait değil.");
                    }
                    if (_muayeneRepository.VarMi(m => m.RandevuId == randevu.Id))
                    {
                        return IslemSonucu.Hata("Bu randevu için zaten bir muayene kaydı var.");
                    }
                    randevu.Durum = RandevuDurumu.Tamamlandi; // kayıt başarılı olursa birlikte kaydedilir
                }

                // Aynı ilaç iki satırda yazıldıysa tek kaleme birleştirilir.
                List<ReceteKalemi> kalemler = muayene.ReceteKalemleri
                    .GroupBy(k => k.IlacId)
                    .Select(g => new ReceteKalemi
                    {
                        IlacId = g.Key,
                        Miktar = g.Sum(k => k.Miktar),
                        Doz = string.Join(" / ", g.Select(k => k.Doz).Where(d => !string.IsNullOrWhiteSpace(d)))
                    })
                    .ToList();

                var kritikUyarilari = new List<string>();
                foreach (ReceteKalemi kalem in kalemler)
                {
                    Ilac ilac = _ilacRepository.GetirId(kalem.IlacId);
                    if (ilac == null)
                    {
                        return IslemSonucu.Hata("Reçetedeki bir ilaç bulunamadı.");
                    }
                    if (ilac.SuresiDolmusMu)
                    {
                        return IslemSonucu.Hata(ilac.Ad + " ilacının son kullanma tarihi geçmiş; reçeteye eklenemez.");
                    }

                    // Yetersiz stokta Ilac sınıfı InvalidOperationException fırlatır; Calistir bunu mesaja çevirir
                    // ve SaveChanges çağrılmadığı için hiçbir değişiklik kaydedilmez.
                    ilac.StoktanDus(kalem.Miktar);
                    kalem.BirimFiyat = ilac.BirimFiyat; // reçete anındaki fiyat saklanır

                    if (ilac.StokKritikMi)
                    {
                        kritikUyarilari.Add(ilac.Ad + " (kalan: " + ilac.StokMiktari + ")");
                    }
                }
                muayene.ReceteKalemleri = kalemler;

                _muayeneRepository.ReceteIleEkle(muayene);

                string mesaj = "Muayene kaydedildi.";
                if (kalemler.Count > 0)
                {
                    mesaj += " " + kalemler.Count + " ilaç stoktan düşüldü. Toplam tutar: " +
                             muayene.ToplamTutar.ToString("N2") + " ₺";
                }
                if (kritikUyarilari.Count > 0)
                {
                    mesaj += "\n\nUyarı, kritik stok seviyesine inen ilaçlar:\n• " + string.Join("\n• ", kritikUyarilari);
                }
                return IslemSonucu.Basari(mesaj);
            });
        }

        public IslemSonucu BilgileriGuncelle(Muayene degisiklikler)
        {
            return Calistir(() =>
            {
                Muayene muayene = Repository.GetirId(degisiklikler.Id);
                if (muayene == null)
                {
                    return IslemSonucu.Hata("Muayene bulunamadı.");
                }
                if (string.IsNullOrWhiteSpace(degisiklikler.Sikayet))
                {
                    return IslemSonucu.Hata("Şikayet (geliş nedeni) boş olamaz.");
                }

                muayene.Sikayet = degisiklikler.Sikayet;
                muayene.Bulgular = degisiklikler.Bulgular;
                muayene.Tani = degisiklikler.Tani;
                muayene.Tedavi = degisiklikler.Tedavi;
                muayene.Ucret = degisiklikler.Ucret;
                muayene.YapayZekaOzeti = degisiklikler.YapayZekaOzeti;
                Repository.Guncelle(muayene);
                return IslemSonucu.Basari("Muayene güncellendi.");
            });
        }

        public IslemSonucu<List<Muayene>> DetayliListele(DateTime baslangic, DateTime bitis)
        {
            return CalistirVeri(() => IslemSonucu<List<Muayene>>.Basari(
                _muayeneRepository.DetayliListele(baslangic, bitis), ""));
        }

        public IslemSonucu<Muayene> DetayliGetir(int muayeneId)
        {
            return CalistirVeri(() =>
            {
                Muayene muayene = _muayeneRepository.DetayliGetir(muayeneId);
                return muayene == null
                    ? IslemSonucu<Muayene>.Hata("Muayene bulunamadı.")
                    : IslemSonucu<Muayene>.Basari(muayene, "");
            });
        }

        public IslemSonucu<List<Ilac>> KullanilabilirIlaclar()
        {
            return CalistirVeri(() => IslemSonucu<List<Ilac>>.Basari(
                _ilacRepository.Listele(i => i.StokMiktari > 0)
                               .Where(i => !i.SuresiDolmusMu)
                               .OrderBy(i => i.Ad)
                               .ToList(), ""));
        }
    }
}
