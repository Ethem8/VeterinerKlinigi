using System.Text;
using VeterinerKlinigi.Business.Sonuclar;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.Business.YapayZeka
{
    /// <summary>Muayene sırasında asistana gönderilen bilgiler (formdaki alanlar + hastanın geçmişi).</summary>
    public class MuayeneBaglami
    {
        /// <summary>Tür, ırk, sahip değil; muayeneleri ve aşıları yüklenmiş hayvan.</summary>
        public Hayvan Hayvan { get; set; }
        public string Sikayet { get; set; }
        public string Bulgular { get; set; }
        public string Tani { get; set; }
        public string Tedavi { get; set; }
        public List<string> ReceteSatirlari { get; set; } = new List<string>();

        /// <summary>Düzenlenen muayene geçmiş listesinde tekrar görünmesin diye.</summary>
        public int HaricMuayeneId { get; set; }
    }

    /// <summary>
    /// Muayene asistanı: hekime ön değerlendirme ve muayene özeti hazırlar.
    /// İstemleri oluşturur, cevabı herhangi bir IYapayZekaAsistani'ndan alır.
    /// Gizlilik: sahibin adı ve telefonu gönderilmez, sadece hastanın klinik bilgileri gönderilir.
    /// </summary>
    public class MuayeneAsistani
    {
        private const int GecmisMuayeneSayisi = 3;

        private readonly IYapayZekaAsistani _asistan;

        public MuayeneAsistani(IYapayZekaAsistani asistan)
        {
            _asistan = asistan ?? throw new ArgumentNullException(nameof(asistan));
        }

        public string AsistanAdi
        {
            get { return _asistan.Ad; }
        }

        public bool HazirMi
        {
            get { return _asistan.HazirMi; }
        }

        /// <summary>Olası ayırıcı tanılar, önerilen tetkikler, dikkat edilecekler ve takip önerisi.</summary>
        public Task<IslemSonucu<string>> OnDegerlendirmeAsync(MuayeneBaglami baglam, CancellationToken iptal = default)
        {
            string hata = Dogrula(baglam);
            if (hata != null)
            {
                return Task.FromResult(IslemSonucu<string>.Hata(hata));
            }

            var istem = new StringBuilder();
            istem.AppendLine("Sen bir veteriner kliniğinde hekime yardım eden deneyimli bir veteriner hekim asistanısın.");
            istem.AppendLine("Aşağıdaki hasta bilgilerine göre hekime kısa bir ön değerlendirme hazırla.");
            istem.AppendLine("Kurallar: Türkçe yaz. Markdown kullanma (yıldız, diyez yok); başlıkları büyük harfle yaz, maddeler için '-' kullan.");
            istem.AppendLine("Kesin tanı koyma, olasılık olarak yaz. İlaç önerirken dozu türe ve kiloya göre hekimin belirlemesi gerektiğini belirt.");
            istem.AppendLine("Toplam 250 kelimeyi geçme. Şu başlıkları kullan:");
            istem.AppendLine("OLASI TANILAR (en olasıdan başla, en fazla 4)");
            istem.AppendLine("ÖNERİLEN EK MUAYENE VE TETKİKLER");
            istem.AppendLine("DİKKAT EDİLECEKLER (alerji, yaş, tür, önceki hastalıklar, aşı durumu)");
            istem.AppendLine("ACİL DURUM BELİRTİLERİ (varsa sahibine söylenmesi gerekenler)");
            istem.AppendLine("TAKİP ÖNERİSİ");
            istem.AppendLine();
            HastaBilgileriniEkle(istem, baglam);

            return _asistan.SorAsync(istem.ToString(), iptal);
        }

        /// <summary>Muayenenin kayda geçecek kısa özeti (hasta kartında ve raporlarda kullanılır).</summary>
        public Task<IslemSonucu<string>> OzetleAsync(MuayeneBaglami baglam, CancellationToken iptal = default)
        {
            string hata = Dogrula(baglam);
            if (hata != null)
            {
                return Task.FromResult(IslemSonucu<string>.Hata(hata));
            }

            var istem = new StringBuilder();
            istem.AppendLine("Aşağıdaki veteriner muayene notlarını, hasta dosyasına girilecek kısa ve resmi bir özete dönüştür.");
            istem.AppendLine("Kurallar: Türkçe, en fazla 4 cümle, düz metin (Markdown yok). Sadece verilen bilgileri kullan, yeni bulgu veya tanı ekleme.");
            istem.AppendLine("Sırayla: geliş nedeni, önemli bulgular, tanı (yazılmışsa), uygulanan tedavi/reçete ve varsa kontrol önerisi.");
            istem.AppendLine("Notlarda olmayan bölümler hakkında hiç cümle yazma; 'tanı belirtilmemiştir', 'bilgi verilmemiştir' gibi ifadeler kullanma.");
            istem.AppendLine();
            HastaBilgileriniEkle(istem, baglam, gecmisDahil: false);

            return _asistan.SorAsync(istem.ToString(), iptal);
        }

        private static string Dogrula(MuayeneBaglami baglam)
        {
            if (baglam?.Hayvan == null)
            {
                return "Önce hastayı seçin.";
            }
            if (string.IsNullOrWhiteSpace(baglam.Sikayet) && string.IsNullOrWhiteSpace(baglam.Bulgular))
            {
                return "Yapay zekanın değerlendirebilmesi için en azından şikayeti veya bulguları yazın.";
            }
            return null;
        }

        private static void HastaBilgileriniEkle(StringBuilder istem, MuayeneBaglami baglam, bool gecmisDahil = true)
        {
            Hayvan h = baglam.Hayvan;
            istem.AppendLine("HASTA");
            istem.AppendLine("- Tür / ırk: " + h.Tur?.Ad + (h.Irk != null ? " / " + h.Irk.Ad : string.Empty));
            istem.AppendLine("- Cinsiyet: " + CinsiyetMetni(h.Cinsiyet) + (h.KisirlastirildiMi ? " (kısırlaştırılmış)" : string.Empty));
            istem.AppendLine("- Yaş: " + h.Yas);
            istem.AppendLine("- Kilo: " + (h.KiloKg.HasValue ? h.KiloKg.Value.ToString("0.##") + " kg" : "bilinmiyor"));
            if (!string.IsNullOrWhiteSpace(h.Notlar))
            {
                istem.AppendLine("- Kayıtlı notlar (alerji, kronik hastalık vb.): " + h.Notlar);
            }

            istem.AppendLine();
            istem.AppendLine("BUGÜNKÜ MUAYENE");
            Satir(istem, "Şikayet", baglam.Sikayet);
            Satir(istem, "Bulgular", baglam.Bulgular);
            Satir(istem, "Tanı (hekimin yazdığı)", baglam.Tani);
            Satir(istem, "Tedavi", baglam.Tedavi);
            if (baglam.ReceteSatirlari.Count > 0)
            {
                istem.AppendLine("- Reçete: " + string.Join("; ", baglam.ReceteSatirlari));
            }

            if (!gecmisDahil)
            {
                return;
            }

            List<Muayene> gecmis = h.Muayeneler
                .Where(m => m.Id != baglam.HaricMuayeneId)
                .OrderByDescending(m => m.Tarih)
                .Take(GecmisMuayeneSayisi)
                .ToList();
            istem.AppendLine();
            istem.AppendLine("ÖNCEKİ MUAYENELER" + (gecmis.Count == 0 ? ": yok" : string.Empty));
            foreach (Muayene m in gecmis)
            {
                istem.AppendLine("- " + m.Tarih.ToString("dd.MM.yyyy") + ": " + m.Sikayet +
                                 (string.IsNullOrWhiteSpace(m.Tani) ? string.Empty : " → tanı: " + m.Tani) +
                                 (string.IsNullOrWhiteSpace(m.Tedavi) ? string.Empty : " → tedavi: " + m.Tedavi));
            }

            // Her aşı için son kayıt
            var asilar = h.AsiKayitlari
                .GroupBy(k => k.AsiId)
                .Select(g => g.OrderByDescending(k => k.UygulamaTarihi).First())
                .ToList();
            istem.AppendLine();
            istem.AppendLine("AŞI DURUMU" + (asilar.Count == 0 ? ": kayıt yok" : string.Empty));
            foreach (AsiKaydi k in asilar)
            {
                istem.AppendLine("- " + k.Asi?.Ad + ": son " + k.UygulamaTarihi.ToString("dd.MM.yyyy") +
                                 (k.SonrakiTarih.HasValue
                                     ? ", sonraki " + k.SonrakiTarih.Value.ToString("dd.MM.yyyy") + (k.GecikmisMi ? " (GECİKMİŞ)" : string.Empty)
                                     : string.Empty));
            }
        }

        private static void Satir(StringBuilder istem, string baslik, string deger)
        {
            if (!string.IsNullOrWhiteSpace(deger))
            {
                istem.AppendLine("- " + baslik + ": " + deger.Trim());
            }
        }

        private static string CinsiyetMetni(Cinsiyet cinsiyet)
        {
            switch (cinsiyet)
            {
                case Cinsiyet.Erkek: return "erkek";
                case Cinsiyet.Disi: return "dişi";
                default: return "belirsiz";
            }
        }
    }
}
