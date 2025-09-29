using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bai3.Models;

namespace Bai3.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbContext _context;

        public HomeController(MyDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var loais = _context.Loais.ToList();
            return View(loais);
        }

        public IActionResult SanPhamTheoLoai(int id)
        {
            var sanPhams = _context.SanPhams
                                   .Where(sp => sp.MaLoai == id)
                                   .Include(sp => sp.Loai)
                                   .ToList();
            return View(sanPhams);
        }
    }
}
