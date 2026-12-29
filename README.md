# Argeya İletişim Projesi

ASP.NET Core MVC ile geliştirilmiş iletişim formu uygulaması. Gönderilen formlar doğrulanır ve
Entity Framework Core ile SQL Server veritabanına kaydedilir.

## Özellikler

- Ad soyad, telefon, e-posta, departman ve mesaj alanlarından oluşan form
- Sunucu tarafı doğrulama ve Türkçe hata mesajları
- Departman seçimi: Muhasebe, Teknik Destek, İnsan Kaynakları
- CSRF koruması (`ValidateAntiForgeryToken`) ve Post/Redirect/Get akışı
- Kayıtları listeleyen test sayfası (`/Iletisim/Index`)

## Kullanılan teknolojiler

- .NET 10, ASP.NET Core MVC
- Entity Framework Core 10
- SQL Server LocalDB
- Bootstrap

## Çalıştırma

Gereksinimler: .NET 10 SDK, SQL Server LocalDB, `dotnet-ef` aracı.

```bash
cd ArgeyaIletisimProjesi
dotnet ef database update
dotnet run --launch-profile http
```

Uygulama `http://localhost:5049` adresinde açılır. Bağlantı cümlesi `appsettings.json` dosyasındadır.

> Not: Kayıt listesi sayfasında giriş kontrolü yoktur, yalnızca test amaçlıdır.
