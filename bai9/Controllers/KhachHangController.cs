using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bai9.Models;

namespace bai9.Controllers
{
    public class KhachHangController : Controller
    {
        // GET: KhachHang
        QLBanSachEntities data = new QLBanSachEntities();

        // GET: Đăng ký
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        // POST: Đăng ký
        [HttpPost]
        public ActionResult DangKy(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra tài khoản đã tồn tại
                var check = data.KhachHangs.FirstOrDefault(c => c.TaiKhoan == kh.TaiKhoan);
                if (check == null)
                {
                    data.KhachHangs.Add(kh);
                    data.SaveChanges();
                    ViewBag.ThongBao = "Đăng ký thành công!";
                    return RedirectToAction("DangNhap");
                }
                else
                {
                    ViewBag.ThongBao = "Tài khoản đã tồn tại!";
                }
            }
            return View();
        }

        // GET: Đăng nhập
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        // POST: Đăng nhập
        [HttpPost]
        public ActionResult DangNhap(string TaiKhoan, string MatKhau)
        {
            var kh = data.KhachHangs.FirstOrDefault(k => k.TaiKhoan == TaiKhoan && k.MatKhau == MatKhau);
            if (kh != null)
            {
                Session["KhachHang"] = kh;
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ThongBao = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        public ActionResult DangXuat()
        {
            Session["KhachHang"] = null;
            return RedirectToAction("Index", "Home");
        }
    }
}