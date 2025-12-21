using ArgeyaletisimProjesi.data;
using ArgeyaletisimProjesi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArgeyaletisimProjesi.Controllers;

public class IletisimController : Controller
{
    private readonly AppDbContext _db;
    private readonly ILogger<IletisimController> _logger;

    public IletisimController(AppDbContext db, ILogger<IletisimController> logger)
    {
        _db = db;
        _logger = logger;
    }

    // Form sayfası (GET)
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Form gönderme (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IletisimFormu model)
    {
        // Validasyon hatası varsa aynı sayfada göster
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            model.CreatedAt = DateTime.UtcNow;

            _db.IletisimFormlari.Add(model);
            await _db.SaveChangesAsync();

            // Başarı mesajı
            TempData["SuccessMessage"] = "Formunuz başarıyla gönderildi.";

            // PRG: Redirect => form sıfırlanır
            return RedirectToAction(nameof(Create));
        }
        catch (Exception ex)
        {
            // Logla (geliştirici için)
            _logger.LogError(ex, "İletişim formu kaydı sırasında hata oluştu.");

            // Kullanıcıya genel mesaj (DB hatası)
            TempData["ErrorMessage"] = "Kayıt sırasında veritabanı hatası oluştu. Lütfen daha sonra tekrar deneyiniz.";

            // Hata durumunda kullanıcı verisi kaybolmasın diye aynı modeli geri bas
            return View(model);
        }
    }

    // Opsiyonel: Kayıtları listelemek için (test amaçlı)
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _db.IletisimFormlari
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return View(items);
    }
}
