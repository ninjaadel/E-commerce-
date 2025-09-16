# Dotnet Store

Bu proje, .NET Core ile geliştirilmiş bir e-ticaret web uygulamasıdır. Kullanıcılar ürünleri inceleyebilir, sepete ekleyebilir, sipariş verebilir ve ödeme işlemlerini gerçekleştirebilir.

## Özellikler
- Ürün listeleme ve detay sayfası
- Kategori bazlı ürün filtreleme
- Kullanıcı ve admin paneli
- Sepet yönetimi
- Sipariş oluşturma ve ödeme entegrasyonu (Iyzipay)
- Admin için sipariş ve ürün yönetimi
- E-posta ile bildirim

## Kurulum
1. Proje klasöründe `dotnet restore` komutunu çalıştırın.
2. `appsettings.Development.json` dosyasındaki veritabanı ve API anahtarlarını düzenleyin.
3. `dotnet run` ile projeyi başlatın.

## Klasör Yapısı
- `Controllers/` - MVC controller dosyaları
- `Models/` - Veri modelleri
- `Views/` - Razor view dosyaları
- `Data/` - Entity Framework veri erişim katmanı
- `Services/` - Servisler (ör. e-posta, kart işlemleri)
- `Migrations/` - Veritabanı migration dosyaları
- `wwwroot/` - Statik dosyalar (css, js, img)

## Katkı Sağlama
Pull request gönderebilir veya issue açabilirsiniz.

## Lisans
MIT

---

### Proje Hakkında
Bu proje, modern bir e-ticaret altyapısı sunmak için Entity Framework, Identity, Iyzipay API ve MVC mimarisi kullanılarak hazırlanmıştır. Geliştirici: [Adınızı buraya yazın]
