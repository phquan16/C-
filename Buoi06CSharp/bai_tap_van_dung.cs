using System.Runtime.InteropServices;

namespace Buoi06CSharp
{
    internal class bai_tap_van_dung
    {
        public static void Run()
        {
            //Nhập 2 số nguyên a và b từ bàn phím, in ra tổng, hiệu, tích và thương thực(lưu ý mẹo để phép chia không bị cắt mất .5!).
            Console.Write("Nhap a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhap b: ");
            double b = double.Parse(Console.ReadLine());
            double tong = a + b;
            double tru = a - b;
            double nhan = a * b;
            double chia = a / b;
            Console.WriteLine("Tong: " + tong + " - tru: " + tru + " - nhan: " + nhan + " - chia" + chia);
            //Nhập chiều dài và chiều rộng (double), tính và in ra chu vi ((dai + rong) * 2) và diện tích hình chữ nhật.
            Console.Write("Nhap chieu dai: ");
            double chieuDai = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap chieu rong: ");
            double chieuRong = Convert.ToDouble(Console.ReadLine());
            double chuVi = (chieuDai + chieuRong) * 2;
            double dienTich = chieuDai * chieuRong;
            Console.WriteLine("Chu vi: " + chuVi + " - Dien tich: " + dienTich);
            //Nhập tên sản phẩm (string), đơn giá (double) và số lượng (int), tính và in ra tổng tiền.
            Console.Write("Nhap ten sp: ");
            string tenSP = Console.ReadLine();
            Console.Write("Nhap don gia: ");
            double donGia = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap so luong: ");
            int soLuong = int.Parse(Console.ReadLine());
            double tinhTong = donGia * soLuong;
            Console.WriteLine("Tong tien" + tinhTong);
            //Nhập điểm Toán, Văn, Anh (double), tính và in ra điểm trung bình 3 môn.
            Console.Write("Nhap Toan: ");
            double toan = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap Van: ");
            double van = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap Tieng Anh: ");
            double tiengAnh = Convert.ToDouble(Console.ReadLine());
            double tinhDiemTB = (toan + van + tiengAnh) / 3;
            Console.WriteLine("Tong Diem: " + tinhDiemTB);
            // Nhập một chuỗi từ bàn phím và dùng double.TryParse(..., out double so) để kiểm tra xem người dùng có nhập số thực hợp lệ không, in kết quả bool và giá trị so.
            Console.Write("Nhap so: ");
            string nhapSo = Console.ReadLine();
            bool hopLe = double.TryParse(nhapSo, out double so);
            Console.WriteLine("Ep kieu hop le: " + hopLe);
            Console.WriteLine("Gia trị nhan duoc: " + so);
        }
    }
}
