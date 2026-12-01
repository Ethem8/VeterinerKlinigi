# Yol Haritası (26 Kasım – 26 Aralık 2026)

Föyde "projenin tek seferde yüklenmesi değil, süreç içinde gelişmesi beklenir" yazıyor. Bu yüzden her çalışma gününde küçük ve anlamlı bir parça tamamlanıp commit'lenir. Her adımın sonunda proje Visual Studio'da derlenip çalıştırılır.

> DevExpress 30 günlük deneme sürümü **2 Aralık** civarında kurulacak. Böylece deneme süresi teslimden sonra (≈1 Ocak) dolar.

## 1. Hafta · 26 Kasım – 2 Aralık: Mimari ve veri katmanı

- [x] 26 Kas · Katmanlı solution yapısı (Entities + UI)
- [x] 26 Kas · Varlık sınıfları, ilişkiler, doğrulamalı property'ler
- [x] 26 Kas · README ve yol haritası
- [x] 28 Kas · DataAccess katmanı: EF Core + SQLite `KlinikDbContext` *(27 Kas'tan kaydı)*
- [x] 28 Kas · Fluent API tablo yapılandırmaları (ilişkiler, uzunluklar, indeksler, soft delete filtresi)
- [x] 29 Kas · İlk migration ve örnek veri (tür/ırk, aşılar, ilaçlar, örnek sahip ve hayvanlar). Uygulama çalıştırıldı; veritabanı oluştu, örnek veriler girdi
- [x] 1 Ara · Generic `IRepository<T>` / `EfRepository<T>` ve tabloya özel repository'ler (sahip, hayvan, randevu, ilaç, aşı kaydı)
- [ ] 2 Ara · **DevExpress kurulumu**, UI'ın DataAccess ile ilk bağlantısı (veritabanı oluşturma testi)

## 2. Hafta · 3 – 9 Aralık: İş katmanı ve ilk ekranlar

- [ ] 3 Ara · Business katmanı: `IslemSonucu` tipi, servis temel sınıfı, doğrulama
- [ ] 4 Ara · Sahip ve Hayvan servisleri (iş kuralları: aynı telefon iki sahipte olamaz vb.)
- [ ] 5 Ara · Ana form: DevExpress `RibbonForm`, menü ve sekmeli (MDI/Tabbed) yapı
- [ ] 6 Ara · Sahipler ekranı: `GridControl` ile listele / ekle / güncelle / sil
- [ ] 7 Ara · Sahip detay formu: `LayoutControl`, girdi doğrulama ve hata mesajları
- [ ] 8 Ara · Hayvanlar ekranı: tür/ırk seçimi (`LookUpEdit`), sahip bağlantısı
- [ ] 9 Ara · Hayvan kartı: geçmiş muayeneler ve aşılar (master-detail grid)

## 3. Hafta · 10 – 16 Aralık: Klinik süreçleri

- [ ] 10 Ara · Tanımlar ekranı: veterinerler, türler/ırklar, aşı türleri
- [ ] 11 Ara · Randevu servisi: çakışma kontrolü, durum geçişleri
- [ ] 12 Ara · Randevu takvimi: DevExpress `SchedulerControl`
- [ ] 13 Ara · Muayene formu: şikayet, bulgu, tanı, tedavi, ücret
- [ ] 14 Ara · Reçete: muayeneye ilaç ekleme, stoktan otomatik düşme (transaction)
- [ ] 15 Ara · Aşı kaydı ve sonraki aşı tarihi hesaplama
- [ ] 16 Ara · Yaklaşan/geciken aşılar listesi

## 4. Hafta · 17 – 23 Aralık: Yapay zeka, stok ve raporlar

- [ ] 17 Ara · İlaç/stok ekranı, kritik stok ve son kullanma tarihi uyarıları
- [ ] 18 Ara · `IYapayZekaAsistani` arayüzü ve `GeminiAsistani` (Gemini `generateContent` REST API, `HttpClient`)
- [ ] 19 Ara · API anahtarının güvenli okunması (`appsettings.Local.json`), hata ve zaman aşımı yönetimi
- [ ] 20 Ara · Muayene asistanı: notları özetleme, hekime ön değerlendirme ve takip önerisi
- [ ] 21 Ara · Raporlar: günlük randevu listesi, muayene/reçete çıktısı (XtraReports, PDF)
- [ ] 22 Ara · Excel'e aktarma ve ana sayfa özet paneli (günün randevuları, kritik stok, geciken aşılar)
- [ ] 23 Ara · Genel hata yönetimi ve loglama, kod temizliği

## 5. Hafta · 24 – 26 Aralık: Teslim

- [ ] 24 Ara · Uçtan uca test, hata düzeltmeleri, README ekran görüntüleri
- [ ] 25 Ara · Yazılı rapor
- [ ] 26 Ara · Sunum/demo provası, son kontrol listesi

## Çalışma şekli

1. Her adımda kod yazılır ve anlamlı bir mesajla commit'lenir.
2. Proje Visual Studio'da derlenir ve çalıştırılır. Hata çıkarsa aynı gün düzeltilir.
3. Ekranlar geliştikçe README'ye ekran görüntüsü eklenir.
