# Veteriner Kliniği Yönetim Sistemi

Bir veteriner kliniğinin günlük işlerini yöneten Windows Forms masaüstü uygulaması: hayvan sahipleri ve hastalar, randevular, muayene ve reçeteler, aşı takibi, ilaç stoğu ve yapay zeka destekli muayene asistanı.

> YMH 219 Nesne Tabanlı Programlama dersi, dönem projesi (bireysel)
> **Durum:** geliştirme aşamasında. Planlanan adımlar için [docs/YOL_HARITASI.md](docs/YOL_HARITASI.md) dosyasına bakın.

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms (GridControl, SchedulerControl, LayoutControl, XtraReports) |
| Veritabanı | SQLite (dosya tabanlı, kurulum gerektirmez) |
| Veri erişimi | Entity Framework Core (Code First, migrations) |
| Yapay zeka | Google Gemini API (`HttpClient` ile), `IYapayZekaAsistani` arayüzü üzerinden |
| Sürüm kontrolü | Git + GitHub |

## Katmanlı mimari

```
VeterinerKlinigi.slnx
└── src/
    ├── VeterinerKlinigi.Entities     Varlık sınıfları (tablolar), arayüzler, enum'lar
    ├── VeterinerKlinigi.DataAccess   EF Core DbContext, yapılandırmalar, generic repository
    ├── VeterinerKlinigi.Business     İş kuralları, doğrulama, servisler (IslemSonucu), yapay zeka servisi
    └── VeterinerKlinigi.UI           DevExpress Windows Forms arayüzü
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`. Arayüz katmanı veritabanına doğrudan erişmez.

## Veritabanı tasarımı

| Tablo | Açıklama | İlişkiler |
|---|---|---|
| `Sahipler` | Hayvan sahipleri (müşteriler) | 1 sahip → N hayvan |
| `Hayvanlar` | Hastalar | N → 1 sahip, tür, ırk |
| `Turler`, `Irklar` | Kedi/Köpek/... ve ırkları | 1 tür → N ırk |
| `Veterinerler` | Hekimler | 1 hekim → N randevu, muayene |
| `Randevular` | Tarih, süre, neden, durum | N → 1 hayvan, hekim |
| `Muayeneler` | Şikayet, bulgu, tanı, tedavi, ücret | N → 1 hayvan, hekim; 0..1 randevu |
| `Ilaclar` | Stok, kritik seviye, fiyat, SKT | |
| `ReceteKalemleri` | Muayenede yazılan ilaçlar | Muayene ↔ İlaç (çoka-çok ara tablo) |
| `Asilar`, `AsiKayitlari` | Aşı türleri ve uygulanan aşılar | N → 1 hayvan, aşı, hekim |

## Nesne tabanlı programlama kavramları

| Kavram | Projedeki karşılığı |
|---|---|
| Soyut sınıf | `BaseEntity` (ortak alanlar), `Kisi` (ortak kişi bilgileri) |
| Kalıtım | `Sahip : Kisi`, `Veteriner : Kisi`, tüm varlıklar `: BaseEntity` |
| Çok biçimlilik | `Kisi.KisaTanim()` her alt sınıfta farklı (`override`) |
| Arayüz | `IEntity`, `IRepository<T>` ve ondan türeyen `ISahipRepository`, `IRandevuRepository`...; `IServis<T>`; `IYapayZekaAsistani` (Gemini ve anahtarsız asistan aynı arayüzü uygular) |
| Kapsülleme | Doğrulamalı property'ler (telefon, e-posta, kilo, stok, ücret) |
| Generic yapılar | `IRepository<T> where T : BaseEntity`, `EfRepository<T>`, `BaseEntityConfiguration<T>` |
| Koleksiyonlar | `List<Hayvan>`, `List<ReceteKalemi>`... ilişkiler |
| İstisna yönetimi | Doğrulamada `ArgumentException`, stokta `InvalidOperationException`; arayüzde anlamlı mesajlar |

## Yapay zeka muayene asistanı

Muayene penceresinde iki buton vardır:

- **Yapay Zeka: Ön Değerlendirme**: şikayet, bulgular, hastanın türü, yaşı, kilosu, notları (alerji vb.), son 3 muayenesi ve aşı durumu Gemini'ye gönderilir. Olası tanılar, önerilen tetkikler, dikkat edilecekler, acil durum belirtileri ve takip önerisi ayrı bir pencerede gösterilir.
- **Yapay Zeka: Özetle**: muayene notlarından hasta dosyası için kısa bir özet üretir. Özet "Yapay Zeka Özeti" alanına yazılır, hekim düzenleyip kaydedebilir. Hasta kartında da görünür.

Tasarım notları:

- `IYapayZekaAsistani` (arayüz) → `GeminiAsistani` (REST, `HttpClient`, `async/await`, `System.Text.Json`) ve `AnahtarsizAsistan` (Null Object). `YapayZekaFabrikasi` ayara göre birini seçer. Muayeneye özel istemler `MuayeneAsistani` sınıfındadır.
- İstek sürerken arayüz donmaz. Form kapanırsa istek iptal edilir (`CancellationToken`). Geçersiz anahtar, kota, zaman aşımı ve bağlantı hataları anlaşılır mesajlara çevrilir.
- **Gizlilik:** sahibin adı ve telefonu gönderilmez, sadece hastanın klinik bilgileri gönderilir.
- Model ayar dosyasından değiştirilebilir. Varsayılan `gemini-3.5-flash-lite`: en hızlı Gemini modeli, düşünme seviyesi varsayılan olarak `minimal` olduğu için muayene sırasında birkaç saniyede cevap verir. Daha ayrıntılı ama yavaş değerlendirme için `gemini-3.6-flash` yazılabilir.

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ethem8/VeterinerKlinigi.git`
2. [DevExpress WinForms](https://www.devexpress.com/products/try/) (30 günlük deneme) kurulu olmalı.
3. `VeterinerKlinigi.slnx` dosyasını Visual Studio 2026 ile açın, `VeterinerKlinigi.UI` projesini başlangıç projesi yapıp **F5**'e basın.
4. SQLite veritabanı ilk açılışta otomatik oluşturulur ve örnek verilerle doldurulur.
5. *(Yapay zeka özelliği için)* [Google AI Studio](https://aistudio.google.com/apikey)'dan ücretsiz bir Gemini API anahtarı alın. `docs/appsettings.Local.ornek.json` dosyasını `%LocalAppData%\VeterinerKlinigi\appsettings.Local.json` olarak kopyalayın ve anahtarı içine yazın. Bu dosya repo klasörünün dışında olduğu için anahtar hiçbir zaman GitHub'a gitmez. Alternatif: `GEMINI_API_KEY` ortam değişkeni. Anahtar yoksa program yine çalışır, sadece yapay zeka butonları "anahtar tanımlı değil" mesajı verir.

## Ekran görüntüleri

*Arayüz geliştirildikçe eklenecek.*

## Öğrenci

**İbrahim Ethem Erkan** · 240541010 · Fırat Üniversitesi
