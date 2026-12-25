using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi04CSharp
{
    internal class D01NangCao
    {
        static void Main(string[] args)
        {
            //D. câu 1
            string hoTen = "Ph-Quan";
            int motNgayLuong = 1500000;
            int soNgayCong = 29;
            int thuong = 1000000;
            bool coDiMuon = false;
            char xepLoai = 'A';
            const double TY_LE_BAO_HIEM = 0.08;
            int luongCoBan = motNgayLuong * soNgayCong;
            double tienBaoHiem = luongCoBan * TY_LE_BAO_HIEM;
            double thucLinh = luongCoBan + thuong - tienBaoHiem;
        }
    }
}
