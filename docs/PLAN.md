# MotoBike — 5 Günlük Geliştirme Planı

Teslim: **24 Aralık 2026 Perşembe**

Tedarikçiler: **CSN Motor** (benzinli ve elektrikli motosiklet), **Strada Mobility** (elektrikli bisiklet, aksesuar).

## Kapsam

| Öncelik | Modül |
|---|---|
| Zorunlu | Model kataloğu, araç stoku (şasi no ile), müşteriler, satış, 2. el alış, aksesuar/parça stoku ve stok hareketleri, kritik stok uyarısı |
| Önemli | Tipe göre evrak kontrol listesi, satış belgesi ve teslim tutanağı (XtraReports), yapay zeka (ilan metni, müşteriye model önerisi, stok asistanı) |
| Zaman kalırsa | Özet paneli ve grafik, Excel'e aktarma, servis modülü |
| Kapsam dışı | Resmi e-fatura, noter işlemleri, tedarikçi B2B entegrasyonu |

## Günlük Plan

### 1. Gün — Pazar 20 Aralık: Altyapı ve veri modeli
- [x] Solution ve katmanlar, EF Core ve DevExpress paketleri
- [x] Entity sınıfları: `AracModeli` (abstract) → `BenzinliMotosiklet`, `ElektrikliMotosiklet`, `ElektrikliBisiklet`; `Arac`, `Musteri`, `Satis`, `Alis`, `Urun`, `StokHareketi`, `EvrakTipi`, `SatisEvrak`
- [x] `MotoBikeContext`, ilişkiler, benzersiz alanlar
- [x] Başlangıç verisi: CSN ve Strada modelleri, aksesuarlar, örnek stok
- [x] İlk migration ve `MotoBikeDB` veritabanının oluşturulması
- [ ] DevExpress Unified Installer (öğrenci yapacak: kayıt ve lisans)
- [ ] GitHub reposunun oluşturulması

### 2. Gün — Pazartesi 21 Aralık: Veri erişimi, iş katmanı, ana form
- [ ] `IRepository<T>` ve `EfRepository<T>` (generic CRUD)
- [ ] Servisler: `ModelService`, `AracService`, `MusteriService`, `UrunService` (doğrulama ve iş kuralları)
- [ ] Ana form: DevExpress Ribbon menü, sekmeli (tabbed) MDI yapı
- [ ] Model kataloğu ve araç stoku ekranı (GridControl, model bazlı stok sayısı, kritik stok vurgusu)
- [ ] Müşteri ekranı (CRUD)

### 3. Gün — Salı 22 Aralık: Satış, alış, stok
- [ ] Satış ekranı: araç ve müşteri seçimi, ödeme tipi, araç durumunun "Satıldı" olması
- [ ] Evrak kontrol listesi: `GerekliEvraklar()` ile tipe göre otomatik oluşturma
- [ ] 2. el alış ekranı: aracın stoğa girmesi
- [ ] Aksesuar/parça ekranı ve stok giriş/çıkış hareketleri
- [ ] Kritik stok uyarı listesi

### 4. Gün — Çarşamba 23 Aralık: Yapay zeka ve belgeler
- [ ] `IAIService` ve sağlayıcı sınıfı (Gemini veya Ollama)
- [ ] İlan metni oluşturucu, müşteriye model önerisi, stok asistanı
- [ ] Satış belgesi ve teslim tutanağı raporu (XtraReports, PDF)
- [ ] Excel'e aktarma, özet paneli (zaman kalırsa)

### 5. Gün — Perşembe 24 Aralık: Teslim
- [ ] Uçtan uca test, hata düzeltmeleri
- [ ] README: ekran görüntüleri ve kurulum adımları
- [ ] Yazılı rapor: ER şeması, sınıf diyagramı, OOP kavramlarının yerleri, karşılaşılan zorluklar
- [ ] Sunum provası ve teslim

## OOP Kavramlarının Karşılıkları

| Kavram | Nerede |
|---|---|
| Soyut sınıf ve kalıtım | `BaseEntity`, `AracModeli` → üç araç tipi |
| Çok biçimlilik | `GerekliEvraklar()`, `GarantiBilgisi()`, `OzellikOzeti()` her tipte farklı |
| Kapsülleme | Property içinde doğrulama: şasi no, TC kimlik no, fiyat, stok adedi |
| Arayüz | `IRepository<T>`, `IAIService`, `IBelgeOlusturucu` |
| Generic ve koleksiyonlar | `IRepository<T>`, `List<T>`, `Dictionary<AracModeli, int>` stok sayımı |
| İstisna yönetimi | Doğrulama, veritabanı ve yapay zeka hatalarında anlamlı mesajlar |
| Katmanlı yapı | Entities, DataAccess, Business, AI, UI |
