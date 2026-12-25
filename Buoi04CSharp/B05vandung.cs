using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi04CSharp
{
    internal class B05vandung
    {
        static void Main(string[] args)
        {
            //Khai báo 5 biến mô tả một sản phẩm (tenSP kiểu string, soLuong kiểu int, giaBan kiểu double, conHang kiểu bool, maLoai kiểu char) và in ra đầy đủ kèm mô tả.
            string tenSP = "Chuot May tinh";
            int soLuong = 4;
            double giaBan = 150000;
            bool conHang = true;
            char maLoai = 'B';
            Console.WriteLine(tenSP + " - So Luong:" + soLuong + " - Gia ban san pham:" + giaBan + " - Ton kho:" + conHang + " - Ma san pham:" + maLoai);
            //Khai báo hai biến double chieuDai và double chieuRong, tạo thêm hai biến double chuVi và double dienTich để C# tự tính, rồi in kết quả.
            double chieuDai = 10.5;
            double chieuRong = 4.5;
            double chuVi = (chieuDai + chieuRong) * 2;
            double dienTich = chieuDai * chieuRong;
            Console.WriteLine("Chu vi hinh chu nhat:" + chuVi + " - Dien Tich:" + dienTich);
            //Viết đoạn code minh họa cập nhật lại giá trị của chính biến int soDu = 500000; sau khi cộng thêm 200000 (dùng soDu = soDu + 200000;), rồi in số dư mới.
            int soDu = 500000;
            soDu = soDu + 200000;
            Console.WriteLine("So du moi:" + soDu);
            //Khai báo hằng const double THUE_VAT = 0.1;, biến int giaGoc = 250000;, tính tienThue và tongThanhToan (đừng quên cộng cả giá gốc!), rồi in cả hai.
            const double THUE_VAT = 0.1;
            int giaGoc = 250000;
            double tienThue = giaGoc * THUE_VAT;
            double tongThanhToan = giaGoc + tienThue;
            Console.WriteLine("So tien thanh toan:" + tongThanhToan);
            //Tạo hai biến int a = 9; int b = 2;, in ra kết quả phép chia nguyên (a / b) và in ra kết quả chia thực có .5 (9.0 / 2) để tự thấy sự khác nhau.
            // biến 1
            int a = 9;
            int b = 2;
            Console.WriteLine("Phep chia:" + (a / b));
            //biến 2
            double c = 9;
            int d = 2;
            Console.WriteLine("Phep chia:" + (c / d));
        }
    }
}
