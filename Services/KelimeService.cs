using KelimeBulmaca.Models;
using Microsoft.AspNetCore.Hosting;
using System.Globalization;

namespace KelimeBulmaca.Services
{
    public class KelimeService
    {
        private List<string> _kelimeHavuzu = new();
        private readonly string _kelimeDosyaYolu;

        public KelimeService(IWebHostEnvironment? environment = null)
        {
            // GitHub'daki TDK kelime listesi için dosya yolu
            // https://github.com/CanNuhlar/Turkce-Kelime-Listesi
            
            // Proje kök dizinini bul
            string projectRoot;
            
            if (environment != null)
            {
                // ASP.NET Core ortamında ContentRootPath kullan
                projectRoot = environment.ContentRootPath;
            }
            else
            {
                // Fallback: Çalışma dizinini kullan
                projectRoot = Directory.GetCurrentDirectory();
                
                // Eğer bin klasöründeyse, bir üst dizine çık
                if (projectRoot.Contains("bin"))
                {
                    var parent = Directory.GetParent(projectRoot);
                    if (parent != null)
                    {
                        var grandParent = parent.Parent;
                        projectRoot = grandParent?.FullName ?? projectRoot;
                    }
                }
            }
            
            _kelimeDosyaYolu = Path.Combine(projectRoot, "Data", "turkce_kelime_listesi.txt");
            
            // Debug: Dosya yolunu konsola yazdır
            Console.WriteLine($"[KelimeService] Proje kök dizini: {projectRoot}");
            Console.WriteLine($"[KelimeService] Kelime dosya yolu: {_kelimeDosyaYolu}");
            Console.WriteLine($"[KelimeService] Dosya var mı: {File.Exists(_kelimeDosyaYolu)}");
            
            KelimeHavuzunuYukle();
        }

        private void KelimeHavuzunuYukle()
        {
            try
            {
                // Dosya yolu kontrolü - önce belirtilen yolda, sonra proje kök dizininde ara
                var dosyaYolu = _kelimeDosyaYolu;
                
                if (!File.Exists(dosyaYolu))
                {
                    // Alternatif yol: ContentRootPath kullan
                    var currentDir = Directory.GetCurrentDirectory();
                    dosyaYolu = Path.Combine(currentDir, "Data", "turkce_kelime_listesi.txt");
                }
                
                if (File.Exists(dosyaYolu))
                {
                    // GitHub'dan indirilen TDK kelime listesini yükle
                    // Dosya UTF-8 encoding ile okunmalı (Türkçe karakterler için)
                    Console.WriteLine($"[KelimeService] Kelime dosyası yükleniyor: {dosyaYolu}");
                    var turkceKultur = new CultureInfo("tr-TR");
                    var kelimeler = File.ReadAllLines(dosyaYolu, System.Text.Encoding.UTF8)
                        .Where(k => !string.IsNullOrWhiteSpace(k))
                        .Select(k => k.Trim().ToUpper(turkceKultur)) // Türkçe karakterler için doğru dönüşüm
                        .Where(k => k.All(char.IsLetter) && k.Length > 0) // Boş stringleri filtrele
                        .Distinct() // Tekrarları kaldır
                        .ToList();
                    _kelimeHavuzu = kelimeler;
                    Console.WriteLine($"[KelimeService] {_kelimeHavuzu.Count} kelime yüklendi.");
                }
                else
                {
                    Console.WriteLine($"[KelimeService] UYARI: Kelime dosyası bulunamadı! Varsayılan kelimeler kullanılıyor.");
                    // Eğer dosya yoksa, örnek kelimeler ekle
                    _kelimeHavuzu = VarsayilanKelimeler();
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda varsayılan kelimeleri kullan
                _kelimeHavuzu = VarsayilanKelimeler();
            }
        }

        private List<string> VarsayilanKelimeler()
        {
            return new List<string>
            {
                "ARABA", "KELIME", "BULMACA", "TÜRKÇE", "PROJE", "KODLAMA",
                "BİLGİ", "SİSTEM", "OYUNCU", "HARF", "KELİME", "YAZILIM",
                "BİLGİSAYAR", "PROGRAMLAMA", "GELİŞTİRME", "UYGULAMA",
                "KATILIMCI", "EKRAN", "FARELİK", "TIKLAMA", "ALAN",
                "KONUM", "FİLTRE", "ÜRETME", "HAVUZ", "KAYNAK",
                "MASA", "SANDALYE", "KAPI", "PENCERE", "KİTAP",
                "KALEM", "DEĞER", "ÖRNEK", "TEST", "DENEME",
                "KULLANICI", "YÖNETİCİ", "YETKİ", "ERİŞİM", "GÜVENLİK",
                "VERİ", "BİLGİ", "KAYIT", "SİLME", "GÜNCELLEME",
                "ARAMA", "BULMA", "LİSTE", "TABLO", "GÖSTERİM"
            };
        }

        private void DosyayaKaydet(List<string> kelimeler)
        {
            try
            {
                var dizin = Path.GetDirectoryName(_kelimeDosyaYolu);
                if (!string.IsNullOrEmpty(dizin) && !Directory.Exists(dizin))
                {
                    Directory.CreateDirectory(dizin);
                }
                File.WriteAllLines(_kelimeDosyaYolu, kelimeler);
            }
            catch
            {
                // Kaydetme hatasını görmezden gel
            }
        }

        public List<Word> HarfSayisinaGoreKelimeler(int harfSayisi, Dictionary<int, char>? pozisyonHarfEslesmesi = null, HashSet<char>? yasakHarfler = null)
        {
            var sonuc = _kelimeHavuzu
                .Where(k => k.Length == harfSayisi)
                .Select(k => new Word { Text = k })
                .ToList();

            // Eğer yasak harfler varsa filtrele
            if (yasakHarfler != null && yasakHarfler.Any())
            {
                sonuc = sonuc.Where(kelime =>
                {
                    // Kelimede yasak harflerden herhangi biri varsa false döndür
                    return !kelime.Text.Any(h => yasakHarfler.Contains(h));
                }).ToList();
            }

            // Eğer pozisyon-harf eşleşmesi varsa filtrele
            if (pozisyonHarfEslesmesi != null && pozisyonHarfEslesmesi.Any())
            {
                sonuc = sonuc.Where(kelime =>
                {
                    foreach (var eslesme in pozisyonHarfEslesmesi)
                    {
                        int pozisyon = eslesme.Key;
                        char harf = eslesme.Value;
                        if (pozisyon >= 0 && pozisyon < kelime.Text.Length)
                        {
                            if (kelime.Text[pozisyon] != harf)
                            {
                                return false;
                            }
                        }
                    }
                    return true;
                }).ToList();
            }

            return sonuc.OrderBy(k => k.Text).ToList();
        }

        public void KelimeEkle(string kelime)
        {
            var turkceKultur = new CultureInfo("tr-TR");
            var temizKelime = kelime.Trim().ToUpper(turkceKultur); // Türkçe karakterler için doğru dönüşüm
            if (!string.IsNullOrEmpty(temizKelime) && 
                temizKelime.All(char.IsLetter) && 
                !_kelimeHavuzu.Contains(temizKelime))
            {
                _kelimeHavuzu.Add(temizKelime);
                DosyayaKaydet(_kelimeHavuzu);
            }
        }

        public int ToplamKelimeSayisi()
        {
            return _kelimeHavuzu.Count;
        }

        public Dictionary<int, int> HarfSayisinaGoreIstatistik()
        {
            return _kelimeHavuzu
                .GroupBy(k => k.Length)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
