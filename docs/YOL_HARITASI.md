# Yol Haritası (26 Kasım – 21 Aralık 2026)

> **Son teslim: 21 Aralık 2026 (Pazartesi).** Plan ilk olarak 26 Aralık'a göre yapılmıştı; 4 Aralık'ta yeni tarihe göre sıkıştırıldı.

Föyde "projenin tek seferde yüklenmesi değil, süreç içinde gelişmesi beklenir" yazıyor. Bu yüzden her çalışma gününde küçük ve anlamlı bir parça tamamlanıp commit'lenir. Her adımın sonunda proje Visual Studio'da derlenip çalıştırılır.

> DevExpress 30 günlük deneme sürümü **4 Aralık**'ta kurulacak; deneme süresi teslimden sonra (≈3 Ocak) dolar.

## Tamamlananlar · 26 Kasım – 1 Aralık: Mimari ve veri katmanı

- [x] 26 Kas · Katmanlı solution yapısı (Entities + UI)
- [x] 26 Kas · Varlık sınıfları, ilişkiler, doğrulamalı property'ler
- [x] 26 Kas · README ve yol haritası
- [x] 28 Kas · DataAccess katmanı: EF Core + SQLite `KlinikDbContext` *(27 Kas'tan kaydı)*
- [x] 28 Kas · Fluent API tablo yapılandırmaları (ilişkiler, uzunluklar, indeksler, soft delete filtresi)
- [x] 29 Kas · İlk migration ve örnek veri. Uygulama çalıştırıldı; veritabanı oluştu, örnek veriler girdi
- [x] 1 Ara · Generic `IRepository<T>` / `EfRepository<T>` ve tabloya özel repository'ler (sahip, hayvan, randevu, ilaç, aşı kaydı)

*(30 Kasım ve 2–6 Aralık'ta çalışılmadı; aradaki adımlar sonraki günlerde ikişer adımla telafi ediliyor.)*

## 1. Hafta · 4 – 6 Aralık: DevExpress ve iş katmanı

- [x] 7 Ara · **DevExpress** (NuGet.org, v26.1 deneme lisansı), UI'ın DevExpress'e ve veri katmanına bağlanması *(4 Ara'dan kaydı)*
- [x] 7 Ara · Business katmanı: `IslemSonucu`, servis temel sınıfı, Sahip ve Hayvan servisleri (aynı telefon iki sahipte olamaz vb.) *(5 Ara'dan kaydı)*
- [x] 8 Ara · Ana form: DevExpress `RibbonForm`, menü ve sekmeli yapı *(6 Ara'dan kaydı)*

## 2. Hafta · 7 – 13 Aralık: Ekranlar ve klinik süreçleri

> 10–14 Aralık'ta çalışılmadı; kalan adımlar 15–21 Aralık'a günde iki adım olacak şekilde yeniden dağıtıldı (commit tarihleri gerçek günleri gösterir).

- [x] 8 Ara · Sahipler ekranı: `GridControl` ile listele / ekle / güncelle / sil, `LayoutControl` detay formu ve girdi doğrulama *(7 Ara'dan kaydı)*
- [x] 8 Ara · Hayvanlar ekranı: tür/ırk seçimi (`LookUpEdit`), sahip bağlantısı
- [x] 9 Ara · Hayvan kartı (randevu, muayene ve aşı geçmişi) ve tür/ırk tanımları ekranı *(veteriner tanımları 10 Ara randevu adımına, aşı türleri 13 Ara aşı adımına taşındı)*
- [x] 15 Ara · Randevu servisi (çakışma kontrolü, çalışma saatleri, durum geçişleri), DevExpress `SchedulerControl` takvimi ve veteriner tanımları *(10 Ara'dan kaydı)*
- [x] 15 Ara · Muayene formu: şikayet, bulgu, tanı, tedavi, ücret
- [x] 15 Ara · Reçete: muayeneye ilaç ekleme, stoktan otomatik düşme (transaction)
- [x] 15 Ara · Aşı kaydı, sonraki aşı tarihi, yaklaşan/geciken aşılar listesi

## 3. Hafta · 14 – 18 Aralık: Stok, yapay zeka ve raporlar

- [x] 15 Ara · İlaç/stok ekranı, kritik stok ve son kullanma tarihi uyarıları
- [x] 16 Ara · `IYapayZekaAsistani` arayüzü, `GeminiAsistani` (Gemini REST API, `HttpClient`), API anahtarının `%LocalAppData%\VeterinerKlinigi\appsettings.Local.json`'dan okunması (repo dışında)
- [x] 16 Ara · Muayene asistanı: notları özetleme, hekime ön değerlendirme ve takip önerisi
- [x] 19 Ara · Raporlar: günlük randevu listesi, muayene/ciro raporu, muayene/reçete çıktısı (XtraReports, PDF) ve Excel'e aktarma
- [x] 19 Ara · Ana sayfa özet paneli (günün randevuları, ciro grafiği, kritik stok, geciken aşılar), genel hata yönetimi

## Teslim · 19 – 21 Aralık

- [ ] 19 Ara · Uçtan uca test, hata düzeltmeleri, README ekran görüntüleri
- [ ] 20 Ara · Yazılı rapor
- [ ] 21 Ara · Son kontrol listesi, sunum/demo provası, **teslim**

## Çalışma şekli

1. Her adımda kod yazılır ve anlamlı bir mesajla commit'lenir.
2. Proje Visual Studio'da derlenir ve çalıştırılır. Hata çıkarsa aynı gün düzeltilir.
3. Ekranlar geliştikçe README'ye ekran görüntüsü eklenir.
4. Bir gün kaçarsa ertesi gün iki adım yapılır; 19–20 Aralık yedek pay olarak da kullanılabilir.
