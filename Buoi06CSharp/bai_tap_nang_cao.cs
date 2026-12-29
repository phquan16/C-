using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi06CSharp
{
    internal class bai_tap_nang_cao
    {
        public static void Run()
        {
            Console.Write("Nhap Ten Khach: ");
            string hoTenKhach = Console.ReadLine();
            Console.Write("Nhap Ten Mon: ");
            string tenMon = Console.ReadLine();
            Console.Write("Don Gia: ");
            int donGia = int.Parse(Console.ReadLine());
            Console.Write("So Ly: ");
            int soLy = int.Parse(Console.ReadLine());
            Console.Write("Khuyen mai: ");
            double phanTramGiam = Convert.ToDouble(Console.ReadLine());
            int tamTinh = donGia * soLy;
            double tienGiam = tamTinh * phanTramGiam;
            double thanhTien = tamTinh - tienGiam;
            Console.WriteLine("Thamh Tien: " +  thanhTien);
        }
    }
}
