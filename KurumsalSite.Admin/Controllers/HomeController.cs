using KurumsalSite.Admin.Models;
using KurumsalSite.Data;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KurumsalSite.Admin.Controllers
{
    public class HomeController(ILogger<HomeController> logger, KurumsalDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var diller = _context.Diller.ToList();
            return View(diller);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
