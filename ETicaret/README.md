# E-Ticaret Projesi

Bu proje, ASP.NET Core 7.0 kullanılarak geliştirilmiş modern bir e-ticaret uygulamasıdır.

## Proje Yapısı

Proje iki ana MVC projesinden oluşmaktadır:

### 1. ETicaret.Web
Ana e-ticaret uygulaması. Müşterilerin ürünleri görüntüleyebileceği, alışveriş yapabileceği ve satıcı olarak ürün ekleyebileceği ana platform.

### 2. ETicaret.Admin
Yönetici paneli. Kategorileri, ürünleri, kullanıcıları ve yorumları yönetebileceğiniz admin arayüzü.

## Özellikler

### Müşteri Özellikleri
- Ürün listeleme ve arama
- Ürün detay görüntüleme
- Sepete ürün ekleme
- Sipariş oluşturma
- Kullanıcı kaydı ve girişi
- Profil yönetimi
- Ürün yorumları ve puanlama

### Satıcı Özellikleri
- Ürün ekleme, düzenleme ve silme
- Kendi ürünlerini listeleme
- Satış raporları

### Admin Özellikleri
- Kategori yönetimi
- Ürün onaylama
- Kullanıcı yönetimi
- Satıcı onaylama
- Yorum moderasyonu

## Teknolojiler

- **Backend**: ASP.NET Core 7.0 MVC
- **Veritabanı**: SQL Server (Entity Framework Core)
- **Authentication**: Cookie-based authentication
- **Password Hashing**: BCrypt
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap

## Kurulum

### Gereksinimler
- .NET 7.0 SDK
- SQL Server (LocalDB önerilir)
- Visual Studio 2022 veya VS Code

### Adımlar

1. Projeyi klonlayın:
```bash
git clone [repository-url]
cd ETicaret
```

2. Veritabanını oluşturun:
```bash
cd ETicaret.Web
dotnet ef database update
```

3. Projeyi çalıştırın:
```bash
dotnet run
```

4. Admin panelini çalıştırın (yeni terminal):
```bash
cd ETicaret.Admin
dotnet run
```

## Veritabanı Yapısı

### Ana Tablolar
- **Users**: Kullanıcı bilgileri
- **Categories**: Ürün kategorileri
- **Products**: Ürün bilgileri
- **Orders**: Siparişler
- **OrderItems**: Sipariş detayları
- **CartItems**: Sepet öğeleri
- **ProductComments**: Ürün yorumları

## Route Yapısı

### E-Ticaret Routes
- `/` - Ana sayfa
- `/about-us` - Hakkımızda
- `/product/{categoryName}-{title}-{id}/details` - Ürün detayı
- `/order/{id}/details` - Sipariş detayı

### Admin Routes
- `/category/{id}/edit` - Kategori düzenleme

## Güvenlik

- Şifreler BCrypt ile hash'lenir
- Authentication middleware kullanılır
- Role-based authorization
- SQL injection koruması (Entity Framework)

## Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Commit yapın (`git commit -m 'Add some AmazingFeature'`)
4. Push yapın (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

## İletişim

Proje hakkında sorularınız için issue açabilirsiniz.
