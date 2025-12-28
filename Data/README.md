# Kelime Listesi Dosyası

Bu klasöre GitHub'daki TDK kelime listesini indirip eklemeniz gerekmektedir.

## Kelime Listesini İndirme

1. GitHub reposuna gidin: https://github.com/CanNuhlar/Turkce-Kelime-Listesi
2. `turkce_kelime_listesi.txt` dosyasını indirin
3. Dosyayı bu `Data` klasörüne kopyalayın

**Direkt İndirme Linki:**
https://raw.githubusercontent.com/CanNuhlar/Turkce-Kelime-Listesi/master/turkce_kelime_listesi.txt

Dosya adı: `turkce_kelime_listesi.txt` (önemli: tam olarak bu ad olmalı)

## Alternatif Yöntemler

### PowerShell Script ile İndirme

Bu klasörde iki PowerShell script bulunmaktadır:

1. **kelime-listesi-indir-basit.ps1** - Basit indirme scripti (önerilen)
   ```powershell
   cd Data
   .\kelime-listesi-indir-basit.ps1
   ```

2. **kelime-listesi-indir.ps1** - Her harf için ayrı dosyaları indirip birleştirir
   ```powershell
   cd Data
   .\kelime-listesi-indir.ps1
   ```

### Manuel İndirme

Windows PowerShell'de şu komutu çalıştırabilirsiniz:

```powershell
cd Data
Invoke-WebRequest -Uri "https://raw.githubusercontent.com/CanNuhlar/Turkce-Kelime-Listesi/master/turkce_kelime_listesi.txt" -OutFile "turkce_kelime_listesi.txt"
```

## Not

- Dosya yaklaşık 76,186 Türkçe kelime içermektedir
- Dosya UTF-8 encoding ile kaydedilmelidir
- Eğer dosya bulunamazsa, sistem varsayılan bir kelime listesi kullanacaktır
