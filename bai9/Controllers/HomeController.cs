using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bai9.Models;

namespace bai9.Controllers
{
    public class HomeController : Controller
    {
        QLBanSachEntities data = new QLBanSachEntities();
        public PartialViewResult ChuDe()
        {
            var dsChuDe = data.ChuDes.OrderBy(c => c.TenChuDe).ToList();
            return PartialView("_ChuDePartial", dsChuDe);
        }
        public ActionResult Index()
        {
            var dsSach = data.Saches.OrderByDescending(s => s.MaSach).Take(8).ToList();
            return View(dsSach);
        }
        public ActionResult ChiTiet(int id)
        {
          
            var sach = data.Saches
                         .Include("ChuDe")
                         .Include("NhaXuatBan")
                         .FirstOrDefault(s => s.MaSach == id);

            if (sach == null)
            {
                return HttpNotFound();
            }

            ViewBag.CungChuDe = data.Saches
                                  .Where(s => s.MaCD == sach.MaCD && s.MaSach != sach.MaSach)
                                  .Take(4)
                                  .ToList();

            return View(sach);
        }
        public ActionResult SachTheoCD(int MaCD)
        {
            var dsSach = data.Saches.Where(s => s.MaCD == MaCD)
                                  .OrderBy(s => s.TenSach)
                                  .ToList();

            var chuDe = data.ChuDes.FirstOrDefault(cd => cd.MaCD == MaCD);
            ViewBag.ChuDe = chuDe?.TenChuDe;

            return View(dsSach);
        }
        public ActionResult TimKiem(string TuKhoa, decimal? GiaTu, decimal? GiaDen)
        {
            QLBanSachEntities db = new QLBanSachEntities();

            // Lấy danh sách tất cả sách
            var ketQua = db.Saches.AsQueryable();

            // Nếu người dùng nhập từ khóa
            if (!string.IsNullOrEmpty(TuKhoa))
            {
                ketQua = ketQua.Where(s => s.TenSach.Contains(TuKhoa));
            }

            // Nếu người dùng chọn khoảng giá
            if (GiaTu.HasValue)
            {
                ketQua = ketQua.Where(s => s.DonGia >= GiaTu.Value);
            }
            if (GiaDen.HasValue)
            {
                ketQua = ketQua.Where(s => s.DonGia <= GiaDen.Value);
            }

            return View(ketQua.ToList());
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}