using Fileuploading.Data;
using Fileuploading.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace Fileuploading.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                // File System Save
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, file.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Database Save
                var model = new FileModel
                {
                    FileName = file.FileName,
                    FilePath = "/uploads/" + file.FileName,
                    FileSize = file.Length
                };

                _db.Files.Add(model);
                await _db.SaveChangesAsync();

                ViewBag.Message = "File system + database dono me save ho gai!";
            }
            else
            {
                ViewBag.Message = "File select karo!";
            }

            return View();
        }
    }
}
