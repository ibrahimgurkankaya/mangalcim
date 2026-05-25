# 🔥 Mangalcım - ASP.NET Core Web Sitesi

**Aydın'ın En Lezzetli Mangal Salonu**

---

## 📋 Özellikler

- ✅ **Koyu & Ateşli Tasarım** — Siyah/turuncu profesyonel tema
- ✅ **Anasayfa** — Hero, öne çıkan ürünler, hakkımızda, CTA
- ✅ **Menü Sayfası** — Kategorilere göre gruplu ürün listesi
- ✅ **Galeri** — Fotoğraf galerisi
- ✅ **Hakkımızda** — Hikaye ve istatistikler
- ✅ **İletişim** — Harita, telefon, sosyal medya
- ✅ **Admin Paneli** — Ürün ekle/sil/aktif-pasif, galeri yönetimi
- ✅ **SQL Server Veritabanı** — Entity Framework Core ile
- ✅ **Mobil Uyumlu** — Responsive tasarım

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) veya SQL Server Express / LocalDB

### Adım 1 — Projeyi Aç
```bash
cd MangalcimWeb
```

### Adım 2 — Bağlantı Dizesini Ayarla
`appsettings.json` dosyasında SQL Server bağlantınızı ayarlayın:
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MangalcimDb;Trusted_Connection=True;"
}
```
> LocalDB kullanıyorsanız değiştirmenize gerek yok!

### Adım 3 — Çalıştır
```bash
dotnet run
```
Uygulama otomatik olarak:
- Veritabanını oluşturur
- Örnek menü ürünlerini yükler
- `https://localhost:5001` adresinde açılır

---

## 🔐 Admin Paneli

**Giriş URL:** `https://localhost:5001/Admin/Login`

| Alan | Değer |
|------|-------|
| Kullanıcı Adı | `admin` |
| Şifre | `Mangalcim2024!` |

> ⚠️ Şifreyi değiştirmek için `appsettings.json` içindeki `AdminCredentials` bölümünü düzenleyin.

### Admin Paneli Özellikleri
- 📊 **Dashboard** — Ürün/galeri sayıları
- 🍖 **Ürün Ekle** — Ad, kategori, fiyat, açıklama, fotoğraf
- 🗑️ **Ürün Sil** — Tek tıkla silme
- 👁️ **Aktif/Pasif** — Ürünü menüden gizle/göster
- 🖼️ **Galeri Yönetimi** — Fotoğraf ekle/sil

---

## 📁 Proje Yapısı

```
MangalcimWeb/
├── Controllers/
│   ├── HomeController.cs      # Anasayfa, menü, galeri, iletişim
│   └── AdminController.cs     # Admin paneli
├── Models/
│   ├── Product.cs             # Ürün modeli
│   └── GalleryImage.cs        # Galeri fotoğraf modeli
├── Data/
│   ├── ApplicationDbContext.cs # EF Core DbContext
│   └── DbSeeder.cs            # Örnek veri
├── Views/
│   ├── Home/                  # Ana site sayfaları
│   ├── Admin/                 # Admin panel sayfaları
│   └── Shared/                # Layout dosyaları
├── wwwroot/
│   ├── css/site.css           # Ana tema
│   └── css/admin.css          # Admin tema
└── appsettings.json           # Yapılandırma
```

---

## 🎨 Tasarım

- **Font:** Playfair Display (başlıklar) + Roboto (gövde)
- **Renkler:** Siyah `#0d0d0d` + Turuncu `#e85d04`
- **İkonlar:** Font Awesome 6
- **Animasyonlar:** CSS + Intersection Observer

---

## 📞 İletişim Bilgilerini Güncelleyin

`Views/Shared/_Layout.cshtml` ve `Views/Home/Contact.cshtml` dosyalarında:
- Adres
- Telefon numarası
- E-posta
- Sosyal medya linkleri

---

*Aydın'ın en lezzetli mangal deneyimi — Mangalcım* 🔥
