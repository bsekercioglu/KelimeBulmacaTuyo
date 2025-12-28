# Basit TDK Kelime Listesi İndirme Scripti
# Eğer turkce_kelime_listesi.txt dosyası varsa onu indirir

Write-Host "TDK Kelime Listesi Indiriliyor..." -ForegroundColor Green

$outputFile = "turkce_kelime_listesi.txt"
$url = "https://raw.githubusercontent.com/CanNuhlar/Turkce-Kelime-Listesi/master/turkce_kelime_listesi.txt"

try {
    Write-Host "  Dosya indiriliyor: $url" -ForegroundColor Yellow
    Invoke-WebRequest -Uri $url -OutFile $outputFile -UseBasicParsing -ErrorAction Stop
    
    $dosyaBoyutu = (Get-Item $outputFile).Length / 1KB
    $satirSayisi = (Get-Content $outputFile | Measure-Object -Line).Lines
    
    Write-Host "`n✓ Dosya basariyla indirildi!" -ForegroundColor Green
    Write-Host "  Dosya boyutu: $([math]::Round($dosyaBoyutu, 2)) KB" -ForegroundColor Cyan
    Write-Host "  Satir sayisi: $satirSayisi" -ForegroundColor Cyan
    Write-Host "`nIslem tamamlandi!" -ForegroundColor Green
}
catch {
    Write-Host "`n✗ Hata olustu!" -ForegroundColor Red
    Write-Host "  Hata mesaji: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "`nAlternatif yontem:" -ForegroundColor Yellow
    Write-Host "  kelime-listesi-indir.ps1 scriptini calistirarak her harf dosyasini ayri ayri indirebilirsiniz." -ForegroundColor Yellow
    exit 1
}
