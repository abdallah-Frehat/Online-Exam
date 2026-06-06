using Microsoft.AspNetCore.Mvc;
using OnlineExam.UI.Models;
using System.Diagnostics;

namespace OnlineExam.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            DBEntities.HopeOnlineExamContext _context = new DBEntities.HopeOnlineExamContext();

            ViewBag.Students = _context.Students.ToList().Count();
            ViewBag.Teachers = _context.Teachers.ToList().Count();
            ViewBag.Questions = _context.Questions.ToList().Count();


            return View();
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
