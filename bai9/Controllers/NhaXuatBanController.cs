using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using bai9.Models;

namespace bai9.Controllers
{
    public class NhaXuatBanController : Controller
    {
        // GET: NhaXuatBan
       
            QLBanSachEntities data = new QLBanSachEntities();

        // Hiển thị danh sách nhà xuất bản
        public ActionResult Index()
        {
            var dsNXB = data.NhaXuatBans.OrderBy(n => n.TenNXB).ToList();
            return View(dsNXB);
        }

        // Hiển thị sách theo nhà xuất bản
        public ActionResult SachTheoNXB(int MaNXB)
        {
            var dsSach = data.Saches
                           .Where(s => s.MaNXB == MaNXB)
                           .OrderBy(s => s.TenSach)
                           .ToList();

            var nxb = data.NhaXuatBans.FirstOrDefault(n => n.MaNXB == MaNXB);
            ViewBag.NXB = nxb?.TenNXB;

            return View(dsSach);
        }
       

    }
}