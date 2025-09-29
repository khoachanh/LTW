using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using Bai2.Models;

namespace Bai2.Controllers
{
    public class PhongBanController : Controller
    {
        string connStr = ConfigurationManager.ConnectionStrings["QLPhongBanConn"].ConnectionString;

        // Hiển thị danh sách phòng ban
        public ActionResult Index()
        {
            var dsPhong = new List<PhongBan>();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM PhongBan", conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    dsPhong.Add(new PhongBan
                    {
                        MaPhong = (int)rd["MaPhong"],
                        TenPhong = rd["TenPhong"].ToString()
                    });
                }
            }
            return View(dsPhong);
        }

        // Hiển thị chi tiết phòng ban
        public ActionResult Details(int id)
        {
            PhongBan pb = null;
            int soNV = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Lấy thông tin phòng ban
                SqlCommand cmd = new SqlCommand("SELECT * FROM PhongBan WHERE MaPhong=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    pb = new PhongBan
                    {
                        MaPhong = (int)rd["MaPhong"],
                        TenPhong = rd["TenPhong"].ToString()
                    };
                }
                rd.Close();

                // Đếm số nhân viên
                cmd = new SqlCommand("SELECT COUNT(*) FROM NhanVien WHERE MaPhong=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                soNV = (int)cmd.ExecuteScalar();
            }

            ViewBag.SoNhanVien = soNV;
            return View(pb);
        }

        // Hiển thị danh sách nhân viên theo phòng
        public ActionResult ListNhanVien(int id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }
            var dsNV = new List<NhanVien>();
            string tenPhong = "";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT HoTen,GioiTinh,ThanhPho,MaNV FROM NhanVien WHERE MaPhong=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    dsNV.Add(new NhanVien
                    {
                        MaNV = (int)rd["MaNV"],
                        HoTen = rd["HoTen"].ToString(),
                        GioiTinh = rd["GioiTinh"].ToString(),
                        ThanhPho = rd["ThanhPho"].ToString(),
                        MaPhong = id
                    });
                }
                rd.Close();

                // Lấy tên phòng ban
                cmd = new SqlCommand("SELECT TenPhong FROM PhongBan WHERE MaPhong=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                tenPhong = (string)cmd.ExecuteScalar();
            }

            ViewBag.TenPhong = tenPhong;
            return View(dsNV);
        }
    }
}
