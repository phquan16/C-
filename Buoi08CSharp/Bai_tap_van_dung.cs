using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi08CSharp
{
    internal class Bai_tap_van_dung
    {
        public static void Run()
        {
            // Nhập tổng số giây (int), đổi và in ra dạng phút và giây dư bằng / và %.
            Console.Write("Nhap tong so giay: ");
            int tongSoGiay = int.Parse(Console.ReadLine());
            int phut = tongSoGiay / 60;
            int giayDu = tongSoGiay % 60;
            Console.WriteLine(phut + "Phut" + giayDu + "Giay");
            // Nhập một số nguyên n, in ra xem n có vừa chẵn vừa lớn hơn 10 không (dùng %, >, &&).
            Console.Write("Nhap so nguyen n: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("n co phai so chan va lon hon 10 khong: " + ((n % 2 == 0) && (n > 10)));
            // Nhập điểm trung bình (double), kiểm tra xem điểm có hợp lệ trong khoảng 0 đến 10 không (bắt buộc dùng &&).
            Console.Write("Nhap diem Tb: ");
            double diemTB = double.Parse(Console.ReadLine());
            Console.WriteLine("Kiem tra diem co hop le khong: " + ((diemTB >= 0) && (diemTB <= 10)));
            // Nhập tuổi (int), kiểm tra xem người dùng có được giảm vé nếu tuổi < 12 HOẶC tuổi >= 60 (dùng ||).
            Console.Write("Nhap tuoi: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Co duoc giam ve khong: " + ((age < 12) || (age >= 60)));
            // Khởi tạo int diem = 50;, lần lượt: cộng thêm 20(+=), tăng thêm 1(++), nhân đôi(*= 2), rồi in kết quả cuối cùng.
            int diem = 50;
            diem += 20;
            diem++;
            diem *= 2;
            Console.WriteLine("In ket qua: " + diem);
        }
    }
}
