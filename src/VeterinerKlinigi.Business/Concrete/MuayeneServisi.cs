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
                return "Reçete yazılmış muayene silinemez. Önce muayeneyi açıp \"Reçeteyi Düzelt\" ile reçeteyi kaldırın " +
                       "(ilaçlar stoğa iade edilir), sonra silebilirsiniz.";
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

        public IslemSonucu BilgileriGuncelle(Muayene degisiklikler, List<ReceteKalemi> yeniRecete = null)
        {
            return Calistir(() =>
            {
                if (degisiklikler == null)
                {
                    return IslemSonucu.Hata("Muayene bilgisi boş.");
                }
                if (string.IsNullOrWhiteSpace(degisiklikler.Sikayet))
                {
                    return IslemSonucu.Hata("Şikayet (geliş nedeni) boş olamaz.");
                }
                if (!_veterinerRepository.VarMi(v => v.Id == degisiklikler.VeterinerId))
                {
                    return IslemSonucu.Hata("Muayeneyi yapan veterineri seçin.");
                }

                // Reçete değişecekse muayene, kalemleri ve ilaçlarıyla birlikte (izlenerek) yüklenir.
                Muayene muayene = yeniRecete == null
                    ? Repository.GetirId(degisiklikler.Id)
                    : _muayeneRepository.DetayliGetir(degisiklikler.Id);
                if (muayene == null)
                {
                    return IslemSonucu.Hata("Muayene bulunamadı.");
                }

                muayene.VeterinerId = degisiklikler.VeterinerId;
                muayene.Sikayet = degisiklikler.Sikayet;
                muayene.Bulgular = degisiklikler.Bulgular;
                muayene.Tani = degisiklikler.Tani;
                muayene.Tedavi = degisiklikler.Tedavi;
                muayene.Ucret = degisiklikler.Ucret;
                if (degisiklikler.YapayZekaOzeti != null)
                {
                    muayene.YapayZekaOzeti = degisiklikler.YapayZekaOzeti;
                }

                if (yeniRecete == null)
                {
                    Repository.Guncelle(muayene);
                    return IslemSonucu.Basari("Muayene güncellendi.");
                }

                return ReceteyiDegistir(muayene, yeniRecete);
            });
        }

        /// <summary>
        /// Eski reçetedeki ilaçları stoğa iade eder, yeni reçeteyi stoktan düşer.
        /// Hata olursa (yetersiz stok vb.) hiçbir değişiklik kaydedilmez.
        /// </summary>
        private IslemSonucu ReceteyiDegistir(Muayene muayene, List<ReceteKalemi> yeniRecete)
        {
            // 1) İade: eski reçetedeki miktarlar stoğa geri eklenir; eski fiyatlar hatırlanır.
            var eskiFiyatlar = new Dictionary<int, decimal>();
            foreach (ReceteKalemi eski in muayene.ReceteKalemleri)
            {
                Ilac ilac = eski.Ilac ?? _ilacRepository.GetirId(eski.IlacId);
                ilac?.StogaEkle(eski.Miktar);
                eskiFiyatlar[eski.IlacId] = eski.BirimFiyat;
            }

            // 2) Yeni reçete: aynı ilaç tek kaleme birleştirilir ve stoktan düşülür.
            List<ReceteKalemi> kalemler = yeniRecete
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

                bool eskiRecetedeVardi = eskiFiyatlar.ContainsKey(ilac.Id);
                if (ilac.SuresiDolmusMu && !eskiRecetedeVardi)
                {
                    return IslemSonucu.Hata(ilac.Ad + " ilacının son kullanma tarihi geçmiş; reçeteye eklenemez.");
                }

                ilac.StoktanDus(kalem.Miktar); // yetersizse InvalidOperationException → mesaj, kayıt yok
                // Reçetede zaten olan ilacın fiyatı korunur, yeni eklenen ilaç güncel fiyattan yazılır.
                kalem.BirimFiyat = eskiRecetedeVardi ? eskiFiyatlar[ilac.Id] : ilac.BirimFiyat;

                if (ilac.StokKritikMi)
                {
                    kritikUyarilari.Add(ilac.Ad + " (kalan: " + ilac.StokMiktari + ")");
                }
            }

            _muayeneRepository.ReceteyiDegistir(muayene, kalemler);

            string mesaj = kalemler.Count == 0
                ? "Muayene güncellendi. Reçete kaldırıldı, ilaçlar stoğa iade edildi."
                : "Muayene ve reçete güncellendi. Eski ilaçlar stoğa iade edildi, yeni reçete stoktan düşüldü.";
            if (kritikUyarilari.Count > 0)
            {
                mesaj += "\n\nUyarı, kritik stok seviyesinde olan ilaçlar:\n• " + string.Join("\n• ", kritikUyarilari);
            }
            return IslemSonucu.Basari(mesaj);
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
