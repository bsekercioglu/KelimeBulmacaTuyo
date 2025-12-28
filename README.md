# Kelime Bulmaca Tüyo Sistemi

Kelime bulmaca oyunları için geliştirilmiş, interaktif tüyo sistemi. TDK kaynaklı 76,000+ Türkçe kelime içeren veritabanı ile çalışır.

## 🎯 Özellikler

- ✅ **Harf Sayısına Göre Filtreleme**: Belirttiğiniz harf sayısına uygun kelimeleri listeler
- ✅ **Pozisyon Bazlı Filtreleme**: Belirli pozisyonlarda olması gereken harfleri belirleyin (yeşil)
- ✅ **Yasak Harf Filtreleme**: Kelimede bulunmaması gereken harfleri belirleyin (kırmızı)
- ✅ **İnteraktif Arayüz**: Mouse ile kolayca harf seçimi ve filtreleme
- ✅ **TDK Kelime Havuzu**: 76,000+ Türkçe kelime ile kapsamlı arama
- ✅ **İstatistikler**: Harf sayılarına göre kelime dağılımı istatistikleri
- ✅ **Progress Bar**: Kelime yükleme sırasında görsel ilerleme göstergesi

## 🚀 Kurulum

### Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows, Linux veya macOS

### Adımlar

1. **Projeyi İndirin veya Klonlayın**
   ```bash
   git clone <repository-url>
   cd KelimeBulmaca
   ```

2. **Kelime Listesini İndirin**

   Kelime listesi dosyasını `Data` klasörüne eklemeniz gerekmektedir:

   **Yöntem 1: PowerShell Script (Önerilen)**
   ```powershell
   cd Data
   .\kelime-listesi-indir-basit.ps1
   ```

   **Yöntem 2: Manuel İndirme**
   - [GitHub Repository](https://github.com/CanNuhlar/Turkce-Kelime-Listesi) sayfasından `turkce_kelime_listesi.txt` dosyasını indirin
   - Dosyayı `Data` klasörüne kopyalayın

   **Yöntem 3: Direkt İndirme**
   ```powershell
   Invoke-WebRequest -Uri "https://raw.githubusercontent.com/CanNuhlar/Turkce-Kelime-Listesi/master/turkce_kelime_listesi.txt" -OutFile "Data\turkce_kelime_listesi.txt"
   ```

3. **Projeyi Çalıştırın**
   ```bash
   dotnet run
   ```

4. **Tarayıcıda Açın**
   - Uygulama `http://localhost:5000` adresinde çalışacaktır
   - Veya terminal çıktısında gösterilen URL'yi kullanın

## 📖 Kullanım

### Temel Kullanım

1. **Harf Sayısını Girin**: 3-15 arası bir sayı girin
2. **Kelimeleri Üret**: "Kelimeleri Üret" butonuna tıklayın
3. **Filtreleme Yapın**:
   - **Tek Tık**: Bir harfe tıklayarak o harfin o pozisyonda olması gerektiğini belirtin (yeşil)
   - **Sağ Tık**: Bir harfe sağ tıklayarak o harfin kelimede hiç bulunmaması gerektiğini belirtin (kırmızı)
4. **Filtreleri Temizle**: "Filtreleri Temizle" butonuyla tüm filtreleri sıfırlayın

### Örnek Senaryo

**Senaryo**: 5 harfli bir kelime arıyorsunuz. İlk harfi "K", üçüncü harfi "L" olmalı ve "E" harfi hiç bulunmamalı.

1. Harf sayısı: `5`
2. Kelimeleri üret butonuna tıklayın
3. İlk harf olarak bir "K" harfine tek tıklayın (pozisyon 0)
4. Üçüncü harf olarak bir "L" harfine tek tıklayın (pozisyon 2)
5. "E" harfine sağ tıklayın (yasak harf)
6. Sonuçlar otomatik olarak filtrelenir

## 🎨 Özellikler Detayı

### Pozisyon Bazlı Filtreleme (Yeşil)
- Bir harfe tek tıklayarak, o harfin belirli bir pozisyonda olması gerektiğini belirtirsiniz
- Örnek: Pozisyon 0'da "K" seçerseniz, tüm sonuçlar "K" ile başlayacaktır
- Aynı harfe tekrar tıklayarak seçimi kaldırabilirsiniz

### Yasak Harf Filtreleme (Kırmızı)
- Bir harfe sağ tıklayarak, o harfin kelimede hiç bulunmaması gerektiğini belirtirsiniz
- Örnek: "E" harfini yasaklarsanız, sonuçlarda "E" içeren kelime olmayacaktır
- Aynı harfe tekrar sağ tıklayarak yasağı kaldırabilirsiniz

### İstatistikler
- Sayfanın alt kısmında toplam kelime sayısı ve harf sayılarına göre dağılım görüntülenir
- Her harf sayısı için kaç kelime olduğunu görebilirsiniz

## 🛠️ Teknolojiler

- **Backend**: ASP.NET Core MVC (.NET 8.0)
- **Dil**: C#
- **Frontend**: HTML5, CSS3, JavaScript (Vanilla)
- **Veritabanı**: TDK Türkçe Kelime Listesi (Text File)
- **Encoding**: UTF-8 (Türkçe karakter desteği)

## 📁 Proje Yapısı

```
KelimeBulmaca/
├── Controllers/
│   └── HomeController.cs          # Ana controller
├── Models/
│   ├── Word.cs                    # Kelime modeli
│   └── WordGrid.cs                # Kelime grid modeli
├── Services/
│   └── KelimeService.cs           # Kelime işleme servisi
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Ana sayfa
│   └── Shared/
│       └── _Layout.cshtml         # Layout şablonu
├── wwwroot/
│   ├── css/
│   │   └── site.css               # Stil dosyası
│   └── js/
│       └── site.js                # JavaScript dosyası
├── Data/
│   ├── turkce_kelime_listesi.txt  # Kelime listesi (indirilmeli)
│   └── kelime-listesi-indir-*.ps1 # İndirme scriptleri
└── Program.cs                     # Uygulama giriş noktası
```

## 🔧 Yapılandırma

### Port Ayarları

Varsayılan port `5000`'dir. Farklı bir port kullanmak için:

```bash
dotnet run --urls "http://localhost:8080"
```

veya `Properties/launchSettings.json` dosyasını düzenleyin.

### Kelime Listesi Konumu

Kelime listesi dosyası varsayılan olarak `Data/turkce_kelime_listesi.txt` konumunda aranır. Farklı bir konum kullanmak için `Services/KelimeService.cs` dosyasındaki `_kelimeDosyaYolu` değişkenini düzenleyin.

## 📝 Notlar

- Kelime listesi dosyası yaklaşık **76,000** Türkçe kelime içerir
- Dosya UTF-8 encoding ile okunur (Türkçe karakterler desteklenir)
- İlk açılışta kelimeler yüklenirken progress bar gösterilir
- Sistem varsayılan olarak Türkçe kültür bilgisini kullanır (`tr-TR`)

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/YeniOzellik`)
3. Değişikliklerinizi commit edin (`git commit -am 'Yeni özellik eklendi'`)
4. Branch'inizi push edin (`git push origin feature/YeniOzellik`)
5. Pull Request oluşturun

## 📄 Lisans

Bu proje eğitim amaçlı olarak geliştirilmiştir.

## 🙏 Teşekkürler

- **TDK Kelime Listesi**: [CanNuhlar/Turkce-Kelime-Listesi](https://github.com/CanNuhlar/Turkce-Kelime-Listesi)
- TDK (Türk Dil Kurumu) kelime havuzu için teşekkürler

## 📞 İletişim

Sorularınız veya önerileriniz için issue açabilirsiniz.

---

**Not**: Bu uygulama kelime bulmaca oyunları için tüyo amaçlıdır. Eğlence ve öğrenme amaçlı kullanılmalıdır.
