using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Lab10.Models
{
    public class CartItem
    {
        public int iMaSP { get; set; }
        public string sTenSP { get; set; }
        public string sAnh { get; set; }
        public decimal dDonGia { get; set; }
        public int iSoLuong { get; set; }

        public decimal ThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        QL_SanPham db = new QL_SanPham();

        public CartItem(int maSP)
        {
            var sp = db.tblSanPhams.SingleOrDefault(n => n.MaSP == maSP);
            if (sp != null)
            {
                iMaSP = sp.MaSP;
                sTenSP = sp.TenSP;
                sAnh = sp.HinhAnh;
                dDonGia = sp.DonGia;
                iSoLuong = 1;
            }
        }
    }
}