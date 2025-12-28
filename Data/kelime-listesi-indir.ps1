# TDK Kelime Listesi İndirme Scripti
# GitHub: https://github.com/CanNuhlar/Turkce-Kelime-Listesi

Write-Host "TDK Kelime Listesi Indiriliyor..." -ForegroundColor Green

$outputFile = "turkce_kelime_listesi.txt"
$baseUrl = "https://raw.githubusercontent.com/CanNuhlar/Turkce-Kelime-Listesi/master/"

# GitHub'da her harf için ayrı dosyalar var, bunları birleştireceğiz
$harfler = @("a", "b", "c", "ç", "d", "e", "f", "g", "h", "i", "ı", "j", "k", "l", "m", "n", "o", "ö", "p", "r", "s", "ş", "t", "u", "ü", "v", "y", "z")

$tumKelimeler = @()

foreach ($harf in $harfler) {
    $dosyaAdi = "$harf.list"
    $url = "$baseUrl$dosyaAdi"
    
    Write-Host "  $dosyaAdi indiriliyor..." -ForegroundColor Yellow
    
    try {
        $response = Invoke-WebRequest -Uri $url -UseBasicParsing -ErrorAction Stop
        $kelimeler = $response.Content -split "`n" | Where-Object { $_.Trim() -ne "" }
        $tumKelimeler += $kelimeler
        Write-Host "    ✓ $($kelimeler.Count) kelime eklendi" -ForegroundColor Green
    }
    catch {
        Write-Host "    ✗ Hata: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Tekrarları kaldır ve sırala
Write-Host "`nKelimeler isleniyor..." -ForegroundColor Green
$tumKelimeler = $tumKelimeler | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne "" } | Sort-Object -Unique

# UTF-8 encoding ile kaydet
[System.IO.File]::WriteAllLines($outputFile, $tumKelimeler, [System.Text.Encoding]::UTF8)

Write-Host "`n✓ Toplam $($tumKelimeler.Count) kelime kaydedildi" -ForegroundColor Green
Write-Host "✓ Dosya: $outputFile" -ForegroundColor Green
Write-Host "`nIslem tamamlandi!" -ForegroundColor Cyan
