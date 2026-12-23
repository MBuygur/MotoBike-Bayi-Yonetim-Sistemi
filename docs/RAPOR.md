# MotoBike Bayi Yönetim Sistemi — Proje Raporu

## 1. Kapak

| | |
|---|---|
| **Ders** | Nesne Tabanlı Programlama (2. Sınıf) — Dönem Projesi |
| **Öğrenci** | Mehmet Berat Uygur |
| **Numara** | 250541006 |
| **Proje adı** | MotoBike Bayi Yönetim Sistemi |
| **GitHub** | https://github.com/MBuygur/MotoBike-Bayi-Yonetim-Sistemi |
| **Teslim tarihi** | 24 Aralık 2026 |

## 2. Özet ve Projenin Amacı

MotoBike, motosiklet ve elektrikli bisiklet satan bir bayinin günlük işlerini tek uygulamada toplayan bir Windows masaüstü uygulamasıdır. Proje, ailemizin işlettiği gerçek bir bayinin ihtiyaçlarına göre tasarlandı:

- *"Şu modelden kaç tane kaldı?"* sorusunun anında cevaplanması ve kritik stok uyarısı,
- satılan her aracın şasi numarasıyla kime gittiğinin takibi,
- araç tipine göre değişen evrakların (plaka, sigorta vb.) eksiksiz toplanması,
- 2. el / takas araç alımı, aksesuar ve parça stoğu,
- satış belgesi ve teslim tutanağının yazdırılması,
- yapay zeka ile ilan metni yazma, müşteriye model önerme ve sipariş önerisi.

Amaç, dönem boyunca öğrenilen nesne tabanlı programlama kavramlarını (kalıtım, çok biçimlilik, kapsülleme, arayüz, generic yapılar, istisna yönetimi, katmanlı mimari) gerçek bir problem üzerinde uygulamaktır.

## 3. Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| **Visual Studio 2026, C#, .NET 10** | Windows Forms masaüstü uygulaması |
| **DevExpress WinForms 26.2** (deneme) | RibbonControl (menü), AccordionControl (sol menü), GridControl (listeler: arama, gruplama, Excel'e aktarma), LayoutControl (formlar), LookUpEdit/SpinEdit/ComboBoxEdit (girdi), CheckedListBoxControl (evrak listesi), ChartControl (grafik), XtraReports (belgeler) |
| **SQL Server 2025** | Veritabanı (föy gereği Access kullanılmadı) |
| **Entity Framework Core 10** | Code-First: tablolar C# sınıflarından migration ile oluşturulur |
| **Google Gemini API** | Yapay zeka özellikleri (HttpClient ile REST çağrısı). Alternatif sağlayıcı: Ollama (yerel model) |
| **Git / GitHub** | Sürüm kontrolü; her geliştirme adımı ayrı commit |

## 4. Veritabanı Tasarımı

Veritabanı `MotoBikeDB`, 11 tablodan oluşur. Tablolar EF Core migration'larıyla oluşturulur (`IlkOlusturma`, `OrnekIslemVerisi`).

| Tablo | Açıklama | İlişkiler |
|---|---|---|
| Markalar | CSN Motor, Strada, Rubena | 1–N Modeller, 1–N Urunler |
| Modeller | Katalog. Üç araç tipi **TPH** ile tek tabloda; `ModelTipi` sütunu alt sınıfı belirtir | N–1 Markalar, 1–N Araclar |
| Araclar | Fiziksel araç: şasi no (benzersiz), renk, km, durum | N–1 Modeller, 1–N Satislar, 1–N Alislar |
| Musteriler | Ad, TC (benzersiz, isteğe bağlı), telefon | 1–N Satislar, 1–N Alislar |
| Satislar | Satış işlemi | N–1 Araclar, N–1 Musteriler, 1–N SatisEvraklari |
| Alislar | 2. el alış | N–1 Araclar, N–1 Musteriler |
| EvrakTipleri | Kimlik, fatura, sigorta, tescil... | 1–N SatisEvraklari |
| SatisEvraklari | Satış ↔ Evrak **çoka-çok** ara tablo + `TeslimAlindi` | Bileşik anahtar (SatisId, EvrakTipiId) |
| Kategoriler | Lastik, aydınlatma, dönüşüm kiti... | 1–N Urunler |
| Urunler | Aksesuar/parça: stok kodu (benzersiz), stok adedi | N–1 Kategoriler, N–1 Markalar |
| StokHareketleri | Giriş/çıkış kayıtları | N–1 Urunler |

```mermaid
erDiagram
    Markalar ||--o{ Modeller : ""
    Markalar |o--o{ Urunler : ""
    Modeller ||--o{ Araclar : ""
    Araclar ||--o{ Satislar : ""
    Araclar ||--o{ Alislar : ""
    Musteriler ||--o{ Satislar : ""
    Musteriler ||--o{ Alislar : ""
    Satislar ||--o{ SatisEvraklari : ""
    EvrakTipleri ||--o{ SatisEvraklari : ""
    Kategoriler ||--o{ Urunler : ""
    Urunler ||--o{ StokHareketleri : ""
```

Silme kuralları: satışı/aracı olan kayıtlar silinemez (`Restrict`); satış silinince evrakları da silinir (`Cascade`).

## 5. Sınıf Yapısı ve Mimari

### Katmanlar

| Proje | İçerik |
|---|---|
| MotoBike.Entities | `BaseEntity`, `AracModeli` hiyerarşisi, `Arac`, `Musteri`, `Satis`, `Alis`, `Urun`, `StokHareketi`, `EvrakTipi`, `SatisEvrak`, `Kategori`, `Marka`, enum'lar |
| MotoBike.DataAccess | `MotoBikeContext`, `IRepository<T>`, `EfRepository<T>`, başlangıç verisi, migration'lar |
| MotoBike.Business | `ServisBase`, `CrudServisi<T>`, `KatalogServisi`, `AracServisi`, `MusteriServisi`, `UrunServisi`, `SatisServisi`, `AlisServisi`, `OzetServisi`, `AsistanServisi`, `IsKuraliException` |
| MotoBike.AI | `IAIService`, `GeminiService`, `OllamaService`, `YapayZekaException` |
| MotoBike.UI | `AnaForm`, `ListeEkrani<T>` ve ekranlar, `KayitFormu` ve formlar, `BelgeRaporu` ve belgeler |

### Ana sınıf hiyerarşisi

```mermaid
classDiagram
    class BaseEntity { <<abstract>> +Id }
    class AracModeli { <<abstract>> +Ad +NakitFiyat +KritikStok +OzellikOzeti()* +GarantiBilgisi()* +GerekliEvraklar() }
    class BenzinliMotosiklet { +MotorHacmiCc +GucKw +UretimGuvencesi }
    class ElektrikliMotosiklet { +MotorGucuW +MenzilKm }
    class ElektrikliBisiklet { +JantBoyu +MotorGucuW +BataryaAh +PlakaGerekir }
    BaseEntity <|-- AracModeli
    AracModeli <|-- BenzinliMotosiklet
    AracModeli <|-- ElektrikliMotosiklet
    AracModeli <|-- ElektrikliBisiklet
    BaseEntity <|-- Arac
    BaseEntity <|-- Musteri
    BaseEntity <|-- Satis
    BaseEntity <|-- Urun
    AracModeli "1" --> "*" Arac
    class IRepository~T~ { <<interface>> }
    class EfRepository~T~
    IRepository~T~ <|.. EfRepository~T~
    class IAIService { <<interface>> +YanitAlAsync() }
    IAIService <|.. GeminiService
    IAIService <|.. OllamaService
    class ServisBase { <<abstract>> #Calistir() }
    class CrudServisi~T~ { <<abstract>> #KayitDogrula() #SilmeDogrula() }
    ServisBase <|-- CrudServisi~T~
    CrudServisi~T~ <|-- KatalogServisi
    CrudServisi~T~ <|-- AracServisi
    CrudServisi~T~ <|-- MusteriServisi
    CrudServisi~T~ <|-- UrunServisi
    ServisBase <|-- SatisServisi
```

### OOP kavramlarının kullanıldığı yerler

| Kavram | Örnek | Açıklama |
|---|---|---|
| **Kalıtım + soyut sınıf** | `AracModeli` | Üç araç tipi ortak alanları (ad, fiyat, kritik stok) miras alır; soyut metotları kendisi yazar |
| **Çok biçimlilik** | `GerekliEvraklar()` | Motosiklette sigorta + tescil eklenir; 250 W ve altı e-bisiklette eklenmez, 250 W üstünde eklenir. `SatisServisi.SatisYap()` tipi bilmeden `model.GerekliEvraklar()` çağırır |
| | `GarantiBilgisi()` | CSN benzinli: 2 yıl/30.000 km (+ bazı modellerde 100.000 km güvence); elektrikli: batarya hariç; Strada: aşınma parçaları hariç |
| | `KayitDogrula()` / `SilmeDogrula()` | `CrudServisi<T>` şablon metodu; her servis kendi kuralını ekler (benzersiz şasi no, satışı olan müşteri silinemez...) |
| | `IcerikEkle()` | `BelgeRaporu` ortak başlık/müşteri/araç bölümünü çizer, belgeler kendi içeriğini ekler |
| **Kapsülleme** | `Musteri.TcKimlikNo` | Resmi algoritmayla doğrulanır; hatalıysa `ArgumentException` |
| | `Urun.HareketUygula()` | Stok adedi yalnızca bu metotla değişir, yetersiz stokta işlem reddedilir |
| | `Arac.SasiNo`, fiyatlar | Boş/negatif değer kabul edilmez |
| **Arayüz** | `IRepository<T>` | CRUD işlemlerinin sözleşmesi; `EfRepository<T>` gerçekleştirir |
| | `IAIService` | Uygulama sağlayıcıyı bilmez; ayardan Gemini veya Ollama seçilir |
| | `IVeriEkrani` | Ribbon düğmeleri hangi ekran açık olursa olsun aynı metotları çağırır |
| **Generic** | `CrudServisi<T>`, `ListeEkrani<T>` | Tek kodla tüm varlıklar için CRUD ve liste ekranı |
| **Koleksiyonlar** | `Dictionary<int,int>` | Model bazlı stok sayımı (`KatalogServisi.StokListesi`) |
| **İstisna yönetimi** | `ServisBase.Calistir()` | SQL 2601/2627 → "kayıt zaten var", 547 → "ilişkili kayıt var"; bağlantı hatası → anlaşılır mesaj. `Mesaj.Dene()` arayüzde tüm hataları yakalar |

## 6. Uygulamanın Tanıtımı (Ekran Görüntüleri)

| Ekran | Görüntü |
|---|---|
| Özet: kartlar, tipe göre stok grafiği, model stokları | ![](ekran-goruntuleri/01-ozet.png) |
| Modeller ve stok (kırmızı: kritik) | ![](ekran-goruntuleri/02-modeller-ve-stok.png) |
| Araçlar (markaya göre gruplu) | ![](ekran-goruntuleri/03-araclar.png) |
| Müşteriler | ![](ekran-goruntuleri/04-musteriler.png) |
| Satışlar ve evrak kontrol listesi | ![](ekran-goruntuleri/05-satislar.png) |
| 2. el alışlar | ![](ekran-goruntuleri/06-2-el-alislar.png) |
| Aksesuar ve parçalar | ![](ekran-goruntuleri/07-aksesuar-ve-parcalar.png) |
| Stok hareketleri | ![](ekran-goruntuleri/08-stok-hareketleri.png) |
| Satış formu: evrak listesi araç tipine göre | ![](ekran-goruntuleri/09-satis-formu.png) |
| Model formu: alanlar tipe göre değişir | ![](ekran-goruntuleri/10-model-formu.png) |

**Temel senaryo:** Modeller ekranında kritik stok görülür → Araçlar ekranında araç seçilip *Satış Yap* → formda evrak listesi ve garanti otomatik gelir → satış kaydedilir, araç "Satıldı" olur → Satışlar ekranında evraklar işaretlenir → *Teslim Tutanağı* yazdırılır → *Stok Asistanı* sipariş önerisi verir.

## 7. Karşılaşılan Zorluklar ve Çözümler

| Zorluk | Çözüm |
|---|---|
| Üç araç tipinin farklı alanları var; ayrı tablolar mı, tek tablo mu? | EF Core **TPH** (tek tablo + `ModelTipi` ayırıcı). Sorgular basit kaldı, ortak `MotorGucuW` sütunu iki tipte paylaşıldı |
| "Stok sayısı" model için mi, araç için mi tutulmalı? | Model (katalog) ile fiziksel araç (şasi no) ayrıldı. Stok sayısı ayrıca tutulmaz, stoktaki araçlardan hesaplanır; böylece tutarsızlık oluşmaz |
| Property doğrulaması EF Core'un veritabanından okumasını bozabilir | Alanlar private backing field'la yazıldı; EF Core okurken alana doğrudan yazar, doğrulama yalnızca kullanıcı girişinde çalışır |
| WinForms'ta uzun ömürlü DbContext eski veri ve takip sorunları çıkarır | Her servis işlemi kendi kısa ömürlü context'ini açar (`ServisBase.Calistir`) |
| Veritabanı hataları kullanıcıya teknik mesaj gösteriyordu | SQL hata kodları `IsKuraliException` ile Türkçe mesajlara çevrildi |
| API anahtarı repoya yüklenmemeli | `appsettings.json` `.gitignore`'da; repoda yalnızca `appsettings.example.json` var |
| İnternet / API anahtarı yokken demo çalışmalı | Yapay zeka ayarlı değilse `AsistanServisi` kural tabanlı çevrimdışı yanıt üretir |
| DevExpress LayoutControl çok satırlı alanları sıkıştırıyordu | Öğe boyut kısıtı (`SizeConstraintsType.Custom`) ile yükseklik sabitlendi |
| DevExpress 30 günlük deneme süresi | Kurulum geliştirme haftasına bırakıldı |

## 8. Sonuç

Uygulama; 11 tablolu ilişkisel veritabanı üzerinde tam CRUD, satış/alış/stok iş kuralları, araç tipine göre değişen evrak ve garanti kuralları, yazdırılabilir belgeler, Excel'e aktarma ve üç yapay zeka özelliğiyle tamamlandı. 22 adımlık uçtan uca test senaryosu (satış, iptal, evrak, 2. el alış, stok hareketi, doğrulamalar, PDF üretimi, yapay zeka hata yönetimi) başarıyla geçti.

**Geliştirilebilecekler:** servis/tamir modülü, kullanıcı girişi ve yetkilendirme, aylık satış raporları, tedarikçi fiyat listelerinin otomatik içe aktarılması.

**GitHub:** https://github.com/MBuygur/MotoBike-Bayi-Yonetim-Sistemi

**Yapay zeka kullanımı:** Uygulamada Google Gemini API kullanıldı. Geliştirme sürecinde kod, tasarım ve dokümantasyon için yapay zeka asistanı (Claude) desteği alındı; ilgili commit'lerde `Co-Authored-By` satırı bulunur.

### Kaynaklar
- Entity Framework Core belgeleri — https://learn.microsoft.com/ef/core
- DevExpress WinForms belgeleri — https://docs.devexpress.com/WindowsForms
- Google Gemini API belgeleri — https://ai.google.dev/gemini-api/docs
- CSN Motor model ve fiyat listesi — https://csnmotor.com.tr
- Strada Mobility ürünleri — https://stradamobility.com
