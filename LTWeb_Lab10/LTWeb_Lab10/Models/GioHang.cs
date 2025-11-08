using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Lab10.Models
{
    public class GioHang
    {
        public List<CartItem> lst { get; set; }

        public GioHang()
        {
            lst = new List<CartItem>();
        }

        public int SoMatHang()
        {
            return lst.Count;
        }

        public int TongSLHang()
        {
            return lst.Sum(n => n.iSoLuong);
        }

        public decimal TongThanhTien()
        {
            return lst.Sum(n => n.ThanhTien);
        }

        public int Them(int maSP)
        {
            CartItem sp = lst.Find(n => n.iMaSP == maSP);
            if (sp == null)
            {
                CartItem item = new CartItem(maSP);
                if (item != null)
                    lst.Add(item);
            }
            else
            {
                sp.iSoLuong++;
            }
            return 1;
        }

        public void Xoa(int maSP)
        {
            lst.RemoveAll(n => n.iMaSP == maSP);
        }

        public void XoaToanBo()
        {
            lst.Clear();
        }
    }
}