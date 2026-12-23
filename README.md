# 🏍️ MotoBike Bayi Yönetim Sistemi

Motosiklet ve elektrikli bisiklet bayileri için **araç stoku, satış, 2. el alış, evrak takibi, aksesuar stoku ve yapay zeka asistanı** içeren Windows masaüstü uygulaması.

> Nesne Tabanlı Programlama (2. Sınıf) dersi dönem projesi · Bireysel · Mehmet Berat Uygur
> Ayrıntılı proje raporu: **[docs/RAPOR.md](docs/RAPOR.md)**

Proje, ailemizin işlettiği gerçek bir motosiklet/bisiklet bayisinin ihtiyaçlarından yola çıkılarak hazırlandı. Katalogdaki modeller, bayinin tedarikçileri **CSN Motor** (benzinli ve elektrikli motosiklet) ve **Strada Mobility** (elektrikli bisiklet) sitelerinde yayımlanan gerçek model bilgileri ve fiyatlarıyla doldurulmuştur.

![Özet ekranı](docs/ekran-goruntuleri/01-ozet.png)

## Özellikler

| Modül | Açıklama |
|---|---|
| **Özet paneli** | Stoktaki araç, kritik stok, bu ayki satış kartları; araç tipine göre stok grafiği (ChartControl) |
| **Model kataloğu ve stok** | 38 gerçek model; model bazlı stok sayısı, kritik seviyedekiler kırmızı |
| **Araçlar** | Her araç şasi numarasıyla takip edilir (Stokta / Rezerve / Satıldı / Serviste) |
| **Müşteriler** | TC kimlik no (resmi algoritmayla) ve telefon doğrulamalı müşteri kartları |
| **Satış** | Araç seçildiğinde **araç tipine göre gerekli evrak listesi** ve garanti bilgisi otomatik gelir |
| **Evrak kontrol listesi** | Her satışta evraklar işaretlenir; eksik evraklı satışlar vurgulanır |
| **2. el alış** | Müşteriden alınan araç 2. el olarak stoğa girer |
| **Aksesuar ve parça stoku** | Stok giriş/çıkış hareketleri, yetersiz stok kontrolü, kritik stok uyarısı |
| **Belgeler** | Satış belgesi ve araç teslim tutanağı (DevExpress XtraReports, PDF'e aktarılabilir) |
| **Excel'e aktarma** | Her liste tek tıkla .xlsx olarak dışa aktarılır |
| **Yapay zeka** | İlan metni oluşturma, müşteriye model önerisi, stok/sipariş asistanı (Google Gemini) |

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / Platform | C# 14, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz | DevExpress WinForms 26.2 (Ribbon, AccordionControl, GridControl, LayoutControl, ChartControl, XtraReports) |
| Veritabanı | Microsoft SQL Server 2025 |
| Veri erişimi | Entity Framework Core 10 (Code-First, migration) |
| Yapay zeka | Google Gemini API (HttpClient) · alternatif: Ollama (yerel model) |
| Sürüm kontrolü | Git + GitHub |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, Visual Studio 2026 (.NET masaüstü geliştirme iş yükü), .NET 10 SDK, SQL Server (Express/Developer/LocalDB), DevExpress WinForms (30 günlük deneme sürümü yeterli).

1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/MBuygur/MotoBike-Bayi-Yonetim-Sistemi.git
   ```
2. `src/MotoBike.UI/appsettings.example.json` dosyasını aynı klasöre **`appsettings.json`** adıyla kopyalayın.
   - SQL Server adınız `localhost` değilse `MotoBikeDb` bağlantı dizesini düzenleyin (ör. `localhost\SQLEXPRESS`).
   - Yapay zeka için [Google AI Studio](https://aistudio.google.com) üzerinden alınan anahtarı `AI:ApiKey` alanına yazın. Anahtar girilmezse uygulama **çevrimdışı modda** çalışır (yapay zeka düğmeleri kural tabanlı sonuç üretir).
3. `MotoBike.slnx` dosyasını Visual Studio ile açın, **MotoBike.UI** projesini başlangıç projesi yapıp çalıştırın (F5).
4. İlk açılışta veritabanı (`MotoBikeDB`) migration'larla **otomatik oluşturulur** ve katalog/örnek verilerle doldurulur.

> `appsettings.json` dosyası `.gitignore` ile repodan hariç tutulur; bağlantı dizesi ve API anahtarı GitHub'a yüklenmez.

Komut satırından migration uygulamak için (isteğe bağlı):
```bash
dotnet tool restore
dotnet dotnet-ef database update --project src/MotoBike.DataAccess --startup-project src/MotoBike.UI
```

## Mimari

```
MotoBike.slnx
├── src/MotoBike.Entities     Varlık sınıfları, kalıtım hiyerarşisi, doğrulama kuralları
├── src/MotoBike.DataAccess   EF Core DbContext, generic repository, migration ve başlangıç verisi
├── src/MotoBike.Business     İş kuralları ve servisler (satış, alış, stok, özet, asistan)
├── src/MotoBike.AI           IAIService arayüzü, GeminiService, OllamaService
├── src/MotoBike.UI           DevExpress arayüzü: ana form, ekranlar, formlar, belgeler
└── docs/                     Rapor, plan, ekran görüntüleri
```

Bağımlılık yönü: `UI → Business → DataAccess → Entities`, `Business → AI → Entities`.

## Nesne Tabanlı Programlama Kavramları

| Kavram | Nerede |
|---|---|
| Soyut sınıf + kalıtım | `AracModeli` → `BenzinliMotosiklet`, `ElektrikliMotosiklet`, `ElektrikliBisiklet` · `ServisBase` → `CrudServisi<T>` → servisler · `ListeEkrani<T>` → 7 ekran · `KayitFormu` → 8 form · `AracFormu` → `AlisFormu` · `BelgeRaporu` → `SatisBelgesi`, `TeslimTutanagi` |
| Çok biçimlilik | `GerekliEvraklar()`, `GarantiBilgisi()`, `OzellikOzeti()` her araç tipinde farklı; `KayitDogrula()` / `SilmeDogrula()` her serviste farklı; `IcerikEkle()` her belgede farklı |
| Arayüz (interface) | `IRepository<T>`, `IAIService` (Gemini/Ollama değiştirilebilir), `IVeriEkrani` |
| Kapsülleme | Property'lerde doğrulama: şasi no, TC kimlik no, telefon, fiyat, stok adedi; `Urun.HareketUygula()` ile stok yalnızca kontrollü değişir |
| Generic ve koleksiyonlar | `IRepository<T>`, `EfRepository<T>`, `CrudServisi<T>`, `ListeEkrani<T>`, `List<T>`, `Dictionary<int,int>` (model bazlı stok sayımı) |
| İstisna yönetimi | `IsKuraliException`, `YapayZekaException`; SQL hataları (benzersizlik, ilişki) anlaşılır mesajlara çevrilir |
| Katmanlı yapı | 5 ayrı proje |

## Veritabanı

11 tablo; araç modelleri TPH (tablo başına hiyerarşi) ile tek tabloda tutulur.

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

## Ekran Görüntüleri

| | |
|---|---|
| ![Modeller](docs/ekran-goruntuleri/02-modeller-ve-stok.png) Modeller ve stok | ![Araçlar](docs/ekran-goruntuleri/03-araclar.png) Araçlar |
| ![Satışlar](docs/ekran-goruntuleri/05-satislar.png) Satışlar ve evrak kontrolü | ![Aksesuar](docs/ekran-goruntuleri/07-aksesuar-ve-parcalar.png) Aksesuar stoku |
| ![Satış formu](docs/ekran-goruntuleri/09-satis-formu.png) Satış formu (tipe göre evrak) | ![Model formu](docs/ekran-goruntuleri/10-model-formu.png) Model formu |

## Yapay Zeka Kullanımı Beyanı

- **Uygulama özelliği olarak:** Google Gemini API ile ilan metni, model önerisi ve stok asistanı.
- **Geliştirme sürecinde:** Kod yazımı, tasarım ve dokümantasyonda yapay zeka asistanı (Claude) desteği alınmıştır; ilgili commit'lerde `Co-Authored-By` satırı bulunur.

## Lisans ve Notlar

- DevExpress bileşenleri deneme lisansıyla kullanılmıştır; deneme süresinde belgelerde "evaluation" filigranı görünür.
- Model bilgileri ve fiyatlar tedarikçi sitelerinden (Aralık 2026) alınmıştır, uygulama içinden güncellenebilir. Örnek müşteriler kurgusaldır.
