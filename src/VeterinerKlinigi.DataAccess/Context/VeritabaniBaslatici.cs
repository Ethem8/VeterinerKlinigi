using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Entities.Concrete;
using VeterinerKlinigi.Entities.Enums;

namespace VeterinerKlinigi.DataAccess.Context
{
    /// <summary>
    /// Uygulama açılırken veritabanını hazırlar: bekleyen migration'ları uygular,
    /// veritabanı boşsa örnek verilerle doldurur.
    /// </summary>
    public static class VeritabaniBaslatici
    {
        public static void Baslat(KlinikDbContext context)
        {
            // Veritabanı dosyası yoksa oluşturur, varsa eksik migration'ları uygular.
            context.Database.Migrate();

            if (!context.Turler.IgnoreQueryFilters().Any())
            {
                OrnekVerileriEkle(context);
            }

            // Önceki sürümlerde oluşturulmuş veritabanlarında da hasta kartları boş görünmesin.
            if (!context.Muayeneler.IgnoreQueryFilters().Any() && !context.AsiKayitlari.IgnoreQueryFilters().Any())
            {
                GecmisOrnekleriniEkle(context);
            }
        }

        /// <summary>
        /// Örnek hastalara geçmiş muayene ve aşı kayıtları ekler (tarihler bugüne göre hesaplanır).
        /// Bir aşının sonraki dozu bilerek geçmiş bırakılır; "geciken aşı" uyarısı böyle görülebilir.
        /// </summary>
        private static void GecmisOrnekleriniEkle(KlinikDbContext context)
        {
            Hayvan pamuk = context.Hayvanlar.FirstOrDefault(h => h.Ad == "Pamuk");
            Hayvan karabas = context.Hayvanlar.FirstOrDefault(h => h.Ad == "Karabaş");
            Hayvan duman = context.Hayvanlar.FirstOrDefault(h => h.Ad == "Duman");
            Hayvan mavis = context.Hayvanlar.FirstOrDefault(h => h.Ad == "Maviş");
            Hayvan lokum = context.Hayvanlar.FirstOrDefault(h => h.Ad == "Lokum");
            Veteriner ayse = context.Veterinerler.FirstOrDefault(v => v.Ad == "Ayşe");
            Veteriner mehmet = context.Veterinerler.FirstOrDefault(v => v.Ad == "Mehmet");

            if (ayse == null || mehmet == null)
            {
                return; // Örnek veriler silinmiş ya da değiştirilmiş; bu adım atlanır.
            }

            DateTime bugun = DateTime.Today;

            MuayeneEkle(context, pamuk, ayse, bugun.AddDays(-180).AddHours(10), "Yıllık kontrol",
                "Genel durum iyi, kilo ve ateş normal.", "Sağlıklı", "Kuduz aşısı yapıldı.", 450m);
            MuayeneEkle(context, karabas, mehmet, bugun.AddDays(-67).AddHours(15), "Sağ ön bacakta topallama",
                "Bilekte hafif şişlik, kırık bulgusu yok.", "Hafif burkulma", "Meloksikam 5 gün, 1 hafta istirahat.", 600m);
            MuayeneEkle(context, duman, ayse, bugun.AddDays(-34).AddHours(11), "Kusma, iştahsızlık",
                "Karın palpasyonu normal, ateş yok.", "Tüy yumağı", "Malt macunu ve sık tarama önerildi.", 350m);
            MuayeneEkle(context, mavis, ayse, bugun.AddDays(-86).AddHours(14), "Gagada uzama",
                "Üst gaga aşırı uzamış.", "Gaga aşırı uzaması", "Gaga törpülendi, mineral taşı önerildi.", 250m);
            MuayeneEkle(context, lokum, mehmet, bugun.AddDays(-140).AddHours(16), "Kontrol ve tırnak kesimi",
                "Dişler ve tüyler sağlıklı.", "Sağlıklı", "Tırnaklar kesildi.", 200m);

            AsiEkle(context, pamuk, ayse, "Kedi Karma (FVRCP)", bugun.AddDays(-372)); // sonraki doz 7 gün gecikmiş
            AsiEkle(context, pamuk, ayse, "Kuduz", bugun.AddDays(-180));
            AsiEkle(context, karabas, mehmet, "Kuduz", bugun.AddDays(-270));
            AsiEkle(context, karabas, mehmet, "İç Parazit", bugun.AddDays(-110));       // sonraki doz 20 gün gecikmiş
            AsiEkle(context, duman, ayse, "Kedi Karma (FVRCP)", bugun.AddDays(-300));
            AsiEkle(context, lokum, mehmet, "Dış Parazit", bugun.AddDays(-38));

            context.SaveChanges();
        }

        private static void MuayeneEkle(KlinikDbContext context, Hayvan hayvan, Veteriner veteriner, DateTime tarih,
                                        string sikayet, string bulgular, string tani, string tedavi, decimal ucret)
        {
            if (hayvan == null)
            {
                return;
            }
            context.Muayeneler.Add(new Muayene
            {
                Hayvan = hayvan, Veteriner = veteriner, Tarih = tarih,
                Sikayet = sikayet, Bulgular = bulgular, Tani = tani, Tedavi = tedavi, Ucret = ucret
            });
        }

        private static void AsiEkle(KlinikDbContext context, Hayvan hayvan, Veteriner veteriner, string asiAdi, DateTime tarih)
        {
            Asi asi = context.Asilar.FirstOrDefault(a => a.Ad == asiAdi);
            if (hayvan == null || asi == null)
            {
                return;
            }
            var kayit = new AsiKaydi { Hayvan = hayvan, Asi = asi, Veteriner = veteriner, UygulamaTarihi = tarih };
            kayit.SonrakiTarihiHesapla();
            context.AsiKayitlari.Add(kayit);
        }

        private static void OrnekVerileriEkle(KlinikDbContext context)
        {
            // Hepsi tek bir işlemde (transaction) eklenir; hata olursa hiçbiri eklenmez.
            using (var islem = context.Database.BeginTransaction())
            {
                // ---------- Türler ve ırklar ----------
                var kedi = YeniTur("Kedi", "Tekir", "Van Kedisi", "British Shorthair", "Scottish Fold", "İran (Persian)", "Melez");
                var kopek = YeniTur("Köpek", "Golden Retriever", "Labrador", "Kangal", "Alman Kurdu", "Pomeranian", "Melez");
                var kus = YeniTur("Kuş", "Muhabbet Kuşu", "Kanarya", "Sultan Papağanı");
                var tavsan = YeniTur("Tavşan", "Hollanda Lop", "Ankara Tavşanı");
                var hamster = YeniTur("Hamster", "Suriye Hamsterı", "Rus Cüce Hamsterı");
                context.Turler.AddRange(kedi, kopek, kus, tavsan, hamster);

                // ---------- Aşı türleri ----------
                context.Asilar.AddRange(
                    new Asi { Ad = "Kuduz", TekrarGun = 365 },
                    new Asi { Ad = "Kedi Karma (FVRCP)", Tur = kedi, TekrarGun = 365 },
                    new Asi { Ad = "Kedi Lösemisi (FeLV)", Tur = kedi, TekrarGun = 365 },
                    new Asi { Ad = "Köpek Karma (DHPPi+L)", Tur = kopek, TekrarGun = 365 },
                    new Asi { Ad = "Bronşin (Kennel Cough)", Tur = kopek, TekrarGun = 365 },
                    new Asi { Ad = "İç Parazit", TekrarGun = 90 },
                    new Asi { Ad = "Dış Parazit", TekrarGun = 60 });

                // ---------- İlaç / sarf malzemesi stoğu ----------
                context.Ilaclar.AddRange(
                    YeniIlac("Amoksisilin 250 mg", "Amoksisilin", IlacBirimi.Tablet, 120, 30, 4.50m, 365),
                    YeniIlac("Meloksikam 5 mg/ml Enjeksiyon", "Meloksikam", IlacBirimi.Ml, 40, 10, 18.00m, 540),
                    YeniIlac("Metronidazol 250 mg", "Metronidazol", IlacBirimi.Tablet, 60, 20, 3.25m, 400),
                    YeniIlac("Serum Fizyolojik 500 ml", "Sodyum klorür", IlacBirimi.Adet, 25, 10, 42.00m, 720),
                    YeniIlac("B Kompleks Vitamin", "B vitaminleri", IlacBirimi.Ml, 15, 20, 9.75m, 300),
                    YeniIlac("Dış Parazit Damlası (Kedi)", "Fipronil", IlacBirimi.Doz, 18, 5, 185.00m, 600),
                    YeniIlac("İç Parazit Tableti (Köpek)", "Prazikuantel + Pirantel", IlacBirimi.Tablet, 8, 10, 95.00m, 600));

                // ---------- Veterinerler ----------
                var vetAyse = new Veteriner
                {
                    Ad = "Ayşe", Soyad = "Kaya", Telefon = "05321112233",
                    Eposta = "ayse.kaya@klinik.local", UzmanlikAlani = "Küçük hayvanlar", DiplomaNo = "VH-2015-0412"
                };
                var vetMehmet = new Veteriner
                {
                    Ad = "Mehmet", Soyad = "Demir", Telefon = "05334445566",
                    Eposta = "mehmet.demir@klinik.local", UzmanlikAlani = "Cerrahi", DiplomaNo = "VH-2011-0178"
                };
                context.Veterinerler.AddRange(vetAyse, vetMehmet);

                // ---------- Örnek sahipler ve hayvanlar ----------
                var ali = new Sahip { Ad = "Ali", Soyad = "Yılmaz", Telefon = "05051234567", Adres = "Elazığ Merkez" };
                ali.Hayvanlar.Add(YeniHayvan("Pamuk", kedi, "Van Kedisi", Cinsiyet.Disi, -3, 4.2m, kisir: true));
                ali.Hayvanlar.Add(YeniHayvan("Karabaş", kopek, "Kangal", Cinsiyet.Erkek, -5, 48.0m));

                var zeynep = new Sahip { Ad = "Zeynep", Soyad = "Arslan", Telefon = "05427654321", Eposta = "zeynep@example.com" };
                zeynep.Hayvanlar.Add(YeniHayvan("Duman", kedi, "British Shorthair", Cinsiyet.Erkek, -1, 5.1m));

                var can = new Sahip { Ad = "Can", Soyad = "Öztürk", Telefon = "05559876543" };
                can.Hayvanlar.Add(YeniHayvan("Maviş", kus, "Muhabbet Kuşu", Cinsiyet.Belirsiz, -2, 0.04m));
                can.Hayvanlar.Add(YeniHayvan("Lokum", tavsan, "Hollanda Lop", Cinsiyet.Disi, -1, 1.8m));

                context.Sahipler.AddRange(ali, zeynep, can);

                // ---------- Bugün ve yarın için örnek randevular (ana sayfa ilk açılışta dolu görünsün) ----------
                DateTime bugun = DateTime.Today;
                DateTime yarin = bugun.AddDays(1);
                context.Randevular.AddRange(
                    new Randevu { Hayvan = can.Hayvanlar[0], Veteriner = vetAyse, BaslangicZamani = bugun.AddHours(10), Neden = "Gaga kontrolü" },
                    new Randevu { Hayvan = can.Hayvanlar[1], Veteriner = vetMehmet, BaslangicZamani = bugun.AddHours(15), Neden = "Dış parazit uygulaması" },
                    new Randevu { Hayvan = ali.Hayvanlar[0], Veteriner = vetAyse, BaslangicZamani = yarin.AddHours(10), Neden = "Yıllık kontrol ve karma aşı" },
                    new Randevu { Hayvan = zeynep.Hayvanlar[0], Veteriner = vetAyse, BaslangicZamani = yarin.AddHours(11), Neden = "İştahsızlık" },
                    new Randevu { Hayvan = ali.Hayvanlar[1], Veteriner = vetMehmet, BaslangicZamani = yarin.AddHours(14), SureDakika = 45, Neden = "Patide yara" });

                context.SaveChanges();
                islem.Commit();
            }
        }

        // ---------- Yardımcılar ----------

        private static Tur YeniTur(string ad, params string[] irklar)
        {
            var tur = new Tur { Ad = ad };
            foreach (string irk in irklar)
            {
                tur.Irklar.Add(new Irk { Ad = irk });
            }
            return tur;
        }

        private static Ilac YeniIlac(string ad, string etkenMadde, IlacBirimi birim, int stok, int kritik, decimal fiyat, int sktGun)
        {
            return new Ilac
            {
                Ad = ad,
                EtkenMadde = etkenMadde,
                Birim = birim,
                StokMiktari = stok,
                KritikSeviye = kritik,
                BirimFiyat = fiyat,
                SonKullanmaTarihi = DateTime.Today.AddDays(sktGun)
            };
        }

        private static Hayvan YeniHayvan(string ad, Tur tur, string irkAdi, Cinsiyet cinsiyet, int yasYil, decimal kilo, bool kisir = false)
        {
            return new Hayvan
            {
                Ad = ad,
                Tur = tur,
                Irk = tur.Irklar.First(i => i.Ad == irkAdi),
                Cinsiyet = cinsiyet,
                DogumTarihi = DateTime.Today.AddYears(yasYil),
                KiloKg = kilo,
                KisirlastirildiMi = kisir
            };
        }
    }
}
