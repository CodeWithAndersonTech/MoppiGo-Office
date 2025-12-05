# MoppiGo Office - Partner Platform

MoppiGo Office, hizmet sağlayıcıların (partnerların) hizmetlerini ve bölgelerini yönetebilecekleri bir web platformudur.

## Özellikler

### 🔐 Kimlik Doğrulama
- E-posta ve şifre ile kayıt/giriş
- Google OAuth ile giriş
- Apple ID ile giriş
- Güvenli oturum yönetimi

### 📍 Bölge Yönetimi
- Hizmet verilen bölgeleri ekleme ve görüntüleme
- Ülke, il, ilçe bazlı bölge seçimi
- Bölge bazlı hizmet yönetimi
- Bölge istatistikleri (aktif/pasif hizmet sayıları)

### 🛠️ Hizmet Yönetimi
- Kategori bazlı hizmet seçimi
- Hizmetleri aktif/pasif yapma
- Bölge bazlı fiyat belirleme
- Hizmet arama ve filtreleme
- Gerçek zamanlı hizmet durumu güncelleme

### 💰 Fiyatlandırma
- Bölge bazlı farklı fiyatlar
- Toplu fiyat güncelleme
- Fiyat geçmişi takibi

### 📊 Dashboard
- Genel istatistikler
- Hızlı erişim menüleri
- Bölge ve hizmet sayıları

### ❓ Onboarding Sistemi
- Her sayfada yardım ikonu
- Sayfaya özel rehber içeriği
- Adım adım kullanım talimatları
- Modern modal tasarım

### 🎨 Kullanıcı Arayüzü
- Modern ve responsive tasarım
- Koyu tema
- Animasyonlu arka plan (floating squares)
- Mobil uyumlu
- Smooth geçişler ve animasyonlar

## Teknolojiler

- **Backend**: ASP.NET Core 8.0 MVC
- **Frontend**: Razor Pages, HTML5, CSS3, JavaScript
- **Authentication**: Cookie Authentication, OAuth 2.0 (Google, Apple)
- **Database**: In-memory data service (geliştirme aşaması)

## Kurulum

### Gereksinimler
- .NET 8.0 SDK
- Visual Studio 2022 veya Rider

### Adımlar

1. Projeyi klonlayın:
```bash
git clone https://github.com/CodeWithAndersonTech/MoppiGo-Office.git
cd MoppiGo-Office
```

2. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

3. OAuth ayarlarını yapılandırın (isteğe bağlı):
`appsettings.json` dosyasında Google ve Apple OAuth bilgilerini güncelleyin:
```json
{
  "Authentication": {
    "Google": {
      "ClientId": "YOUR_GOOGLE_CLIENT_ID",
      "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
    },
    "Apple": {
      "ClientId": "YOUR_APPLE_CLIENT_ID",
      "TeamId": "YOUR_APPLE_TEAM_ID",
      "KeyId": "YOUR_APPLE_KEY_ID",
      "PrivateKey": "YOUR_APPLE_PRIVATE_KEY"
    }
  }
}
```

4. Uygulamayı çalıştırın:
```bash
dotnet run --project MoppiGo.Office
```

5. Tarayıcıda açın:
```
https://localhost:5151
```

## Test Hesapları

Uygulama test hesaplarıyla birlikte gelir:
- **E-posta**: partner1@moppigo.com | **Şifre**: 123456
- **E-posta**: partner2@moppigo.com | **Şifre**: 123456
- **E-posta**: partner3@moppigo.com | **Şifre**: 123456

## Proje Yapısı

```
MoppiGo.Office/
├── Controllers/
│   └── PartnerController.cs          # Ana controller
├── Models/
│   ├── Partner.cs                    # Partner modeli
│   ├── Region.cs                     # Bölge modeli
│   ├── SystemService.cs              # Sistem hizmet modeli
│   ├── PartnerService.cs             # Partner hizmet modeli
│   ├── ServiceCategory.cs            # Hizmet kategori modeli
│   ├── ServiceRegionPrice.cs         # Bölge fiyat modeli
│   ├── DummyDataService.cs           # In-memory data service
│   └── ViewModels/                   # View modelleri
├── Views/
│   └── Partner/                      # Partner view'ları
│       ├── Login.cshtml
│       ├── Register.cshtml
│       ├── Dashboard.cshtml
│       ├── Regions.cshtml
│       ├── Services.cshtml
│       ├── CategoryServices.cshtml
│       ├── SetPrice.cshtml
│       ├── RegionServices.cshtml
│       └── RegionServiceDetail.cshtml
├── wwwroot/
│   ├── css/
│   │   ├── site.css
│   │   └── onboarding.css            # Onboarding stilleri
│   └── js/
│       ├── floating-squares.js       # Animasyonlu arka plan
│       └── onboarding.js             # Onboarding sistemi
└── Program.cs                        # Uygulama giriş noktası
```

## Ekran Görüntüleri

### Giriş Sayfası
- E-posta/şifre girişi
- Google ve Apple ile giriş seçenekleri
- Animasyonlu arka plan

### Dashboard
- Genel istatistikler
- Hızlı erişim kartları
- Bölge ve hizmet sayıları

### Hizmet Yönetimi
- Kategori seçimi
- Switch ile aktif/pasif yapma
- Arama ve filtreleme
- Fiyat belirleme

### Bölge Hizmetleri
- Bölge bazlı görünüm
- Aktif/pasif hizmet sayıları
- Detaylı hizmet yönetimi

## Geliştirme Notları

### Veri Yönetimi
Şu anda uygulama in-memory data service kullanmaktadır. Production ortamı için:
- Entity Framework Core ile veritabanı entegrasyonu
- SQL Server veya PostgreSQL
- Migration sistemi

### Güvenlik
- HTTPS zorunlu
- CSRF koruması
- XSS koruması
- Güvenli oturum yönetimi

### Performans
- Lazy loading
- Caching stratejileri
- CDN kullanımı (production)

## Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Branch'inizi push edin (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun

## Lisans

Bu proje özel bir projedir.

## İletişim

Proje Sahibi - [@CodeWithAndersonTech](https://github.com/CodeWithAndersonTech)

Proje Linki: [https://github.com/CodeWithAndersonTech/MoppiGo-Office](https://github.com/CodeWithAndersonTech/MoppiGo-Office)

