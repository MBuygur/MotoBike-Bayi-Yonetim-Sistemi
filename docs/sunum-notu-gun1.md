# Sunum Notu — 1. Gün (20 Aralık): Altyapı ve Veri Modeli

## 1. Kurulumlar — ne kurduk, neden?
| Kurulan | Ne işe yarıyor? |
|---|---|
| Visual Studio 2026 (.NET masaüstü) | C# ile Windows Forms uygulaması yazmak için |
| SQL Server 2025 + SSMS 22 | Verileri tutan veritabanı ve onu görsel yöneten araç (föy: Access hariç) |
| .NET 10 + Entity Framework Core 10 | C# sınıflarından veritabanı tablolarını otomatik üretmek ve veriye erişmek için |
| DevExpress.Win paketi | Föyün zorunlu tuttuğu arayüz bileşenleri (Ribbon, GridControl, rapor) |
| Git + GitHub | Sürüm kontrolü; her adım ayrı commit (föy zorunluluğu) |

## 2. Proje yapısı — neden 5 katman?
| Katman | Görevi |
|---|---|
| **Entities** | Sınıflar: Araç, Müşteri, Satış… (verinin şekli ve kuralları) |
| **DataAccess** | Veritabanı bağlantısı, tablolar, başlangıç verisi |
| **Business** | İş kuralları (ör. satılmış araç tekrar satılamaz) — 2. gün |
| **AI** | Yapay zeka servisi (Gemini) — 4. gün |
| **UI** | DevExpress ekranları — 2. gün |

Böylece arayüz, iş mantığı ve veri erişimi birbirinden ayrı (föy: katmanlı yapı).

## 3. Tablolar — hangi veriyi neden tutuyoruz?
| Tablo | Tuttuğu veri | Neden? |
|---|---|---|
| Markalar | CSN Motor, Strada, Rubena | Model ve ürünleri markaya bağlamak |
| Modeller | Katalog: Blaze, Dakar, E-Lite… (38 model) | "Bu modelden kaç tane kaldı?" sorusu modele göre sorulur |
| Araclar | Bayideki her araç: şasi no, renk, durum | Hangi araç satıldı, kime gitti takibi |
| Musteriler | Ad, TC, telefon | Satış ve alış kayıtları |
| Satislar / Alislar | Satış ve 2. el alış işlemleri | Alış-satış geçmişi |
| EvrakTipleri / SatisEvraklari | Hangi satışta hangi evrak teslim alındı | Eksik evrak takibi |
| Kategoriler / Urunler | Aksesuar ve parça, adetle | Far, lastik, kit stoğu |
| StokHareketleri | Ürün giriş/çıkışları | Stoğun neden değiştiğini görmek |

## 4. OOP kavramları — nerede kullandık?
- **Soyut sınıf + kalıtım:** `AracModeli` → `BenzinliMotosiklet`, `ElektrikliMotosiklet`, `ElektrikliBisiklet`
- **Çok biçimlilik:** `GerekliEvraklar()` — motosiklette sigorta + plaka istenir, 250 W e-bisiklette istenmez. `GarantiBilgisi()` her tipte farklı.
- **Kapsülleme:** TC kimlik no (resmi algoritma), şasi no, fiyat, stok adedi property içinde doğrulanır; hatalıysa anlamlı mesaj verilir.
- **İstisna yönetimi:** Stokta olandan fazla ürün çıkışı `InvalidOperationException` ile engellenir.
- **Koleksiyonlar:** Her model kendi araç listesini (`ICollection<Arac>`) tutar.

## 5. Sonuç
- Veritabanı (`MotoBikeDB`, 11 tablo) gerçek CSN ve Strada verileriyle oluşturuldu.
- Testte: evrak listeleri ve garanti metinleri tipe göre doğru geldi, hatalı TC ve fazla stok çıkışı engellendi, kritik stoklar işaretlendi.
- 6 commit atıldı, kod GitHub'a gönderildi: https://github.com/MBuygur/MotoBike-Bayi-Yonetim-Sistemi

**Yarın:** Generic repository, iş katmanı, DevExpress ana form, model/stok ve müşteri ekranları.
