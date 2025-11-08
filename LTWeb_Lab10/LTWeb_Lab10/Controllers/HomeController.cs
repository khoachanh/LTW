using LTWeb_Lab10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb_Lab10.Controllers
{
    public class HomeController : Controller
    {
        QL_SanPham data = new QL_SanPham();
        public ActionResult Index()
        {
            var sanPham = data.tblSanPhams.ToList();

            if (Session["KhachHang"] != null)
            {
                var kh = Session["KhachHang"] as tblKhachHang;
                ViewBag.TenKH = kh.TenKH;
            }

            return View(sanPham);
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(string tenDangNhap, string matKhau)
        {

            var kh = data.tblKhachHangs
                        .FirstOrDefault(k => k.TenDangNhap == tenDangNhap && k.MatKhau == matKhau);

            if (kh != null)
            {
                Session["KhachHang"] = kh;
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }
        }
        public ActionResult DangXuat()
        {
            Session["KhachHang"] = null;
            return RedirectToAction("DangNhap");
        }
        public ActionResult ThemMatHang(int msp)
        {
            GioHang gh = Session["gh"] as GioHang;
            if (gh == null)
            {
                gh = new GioHang();
            }

            gh.Them(msp);
            Session["gh"] = gh;

            return RedirectToAction("Index", "Home");
        }

        public ActionResult XemGioHang()
        {
            GioHang gh = Session["gh"] as GioHang;
            if (gh == null)
            {
                gh = new GioHang();
                Session["gh"] = gh;
            }

            return View(gh);
        }
        public ActionResult ThanhToan()
        {
            var kh = Session["KhachHang"] as tblKhachHang;
            var gh = Session["gh"] as GioHang;

            if (kh == null)
                return RedirectToAction("DangNhap", "Home");

            if (gh == null || gh.lst.Count == 0)
                return RedirectToAction("XemGioHang", "Home");

            ViewBag.KhachHang = kh;
            ViewBag.GioHang = gh;

            return View();
        }

        [HttpPost]
        public ActionResult TaoDonDatHang(DateTime txtDate)
        {
            var kh = Session["KhachHang"] as tblKhachHang;
            var gh = Session["gh"] as GioHang;

            if (kh == null)
                return RedirectToAction("DangNhap", "Home");

            if (gh == null || gh.lst.Count == 0)
                return RedirectToAction("XemGioHang", "Home");

            var hd = new tblHoaDon
            {
                MaKH = kh.MaKH,
                NgayHoaDon = DateTime.Now
            };

            data.tblHoaDons.Add(hd);
            data.SaveChanges();

            foreach (var item in gh.lst)
            {
                var ct = new tblChiTiet
                {
                    MaHD = hd.MaHoaDon,
                    MaSP = item.iMaSP,
                    SoLuong = item.iSoLuong
                };
                data.tblChiTiets.Add(ct);
            }

            data.SaveChanges();

            Session["gh"] = null;

            ViewBag.ThongBao = "Đặt hàng thành công!";
            return View("ThongBaoThanhCong");
        }
    }
}