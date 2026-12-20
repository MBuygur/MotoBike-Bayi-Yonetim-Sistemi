# MotoBike Bayi Yönetim Sistemi

Motosiklet ve bisiklet bayileri için araç stoku, müşteri, satış ve servis süreçlerini yöneten masaüstü uygulaması.
Nesne Tabanlı Programlama dersi dönem projesidir.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- DevExpress WinForms
- SQL Server + Entity Framework Core
- Yapay zeka entegrasyonu

## Proje Yapısı

| Proje | Görevi |
|---|---|
| `MotoBike.Entities` | Varlık sınıfları |
| `MotoBike.DataAccess` | EF Core, veritabanı erişimi |
| `MotoBike.Business` | İş kuralları |
| `MotoBike.AI` | Yapay zeka servisleri |
| `MotoBike.UI` | DevExpress arayüzü |

## Çalıştırma

1. SQL Server kurulu ve çalışır durumda olmalıdır.
2. `src/MotoBike.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın ve bağlantı dizesini düzenleyin.
3. `MotoBike.slnx` dosyasını Visual Studio ile açıp `MotoBike.UI` projesini başlatın.
