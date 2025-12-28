using Microsoft.AspNetCore.Mvc;
using KelimeBulmaca.Services;
using KelimeBulmaca.Models;

namespace KelimeBulmaca.Controllers
{
    public class HomeController : Controller
    {
        private readonly KelimeService _kelimeService;

        public HomeController(KelimeService kelimeService)
        {
            _kelimeService = kelimeService;
        }

        public IActionResult Index()
        {
            var toplamKelime = _kelimeService.ToplamKelimeSayisi();
            var istatistikler = _kelimeService.HarfSayisinaGoreIstatistik();
            
            ViewBag.ToplamKelime = toplamKelime;
            ViewBag.Istatistikler = istatistikler;
            
            return View();
        }

        [HttpPost]
        public IActionResult KelimeleriGetir([FromBody] KelimeIstekModel model)
        {
            if (model == null || model.HarfSayisi <= 0)
            {
                return Json(new { success = false, message = "Geçersiz harf sayısı" });
            }

            Dictionary<int, char>? pozisyonHarf = null;
            if (model.SeciliPozisyonlar != null && model.SeciliPozisyonlar.Any())
            {
                pozisyonHarf = new Dictionary<int, char>();
                foreach (var pozisyon in model.SeciliPozisyonlar)
                {
                    var parcalar = pozisyon.Split(':');
                    if (parcalar.Length == 2 && int.TryParse(parcalar[0], out int poz) && parcalar[1].Length == 1)
                    {
                        pozisyonHarf[poz] = parcalar[1][0];
                    }
                }
            }

            HashSet<char>? yasakHarfler = null;
            if (model.YasakHarfler != null && model.YasakHarfler.Any())
            {
                yasakHarfler = new HashSet<char>(model.YasakHarfler.Select(h => h[0]));
            }

            var kelimeler = _kelimeService.HarfSayisinaGoreKelimeler(model.HarfSayisi, pozisyonHarf, yasakHarfler);

            return Json(new 
            { 
                success = true, 
                kelimeler = kelimeler.Select(k => k.Text).ToList(),
                toplamKelimeSayisi = _kelimeService.ToplamKelimeSayisi()
            });
        }
    }

    public class KelimeIstekModel
    {
        public int HarfSayisi { get; set; }
        public List<string>? SeciliPozisyonlar { get; set; }
        public List<string>? YasakHarfler { get; set; }
    }
}
