using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

namespace Buoi06CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Chon bai muon chay (1, 2, 3...): ");
            int chon = int.Parse(Console.ReadLine());

            switch (chon)
            {
                case 1:
                    bai_tap_van_dung.Run();
                    break;
                case 2:
                    bai_tap_nang_cao.Run();
                    break;
                case 3:
                    Program.Run();
                    break;
                default:
                    Console.WriteLine("Khong co bai nay!");
                    break;
            }
        }
            public static void Run()
            {
                //Ph-Quan Buoi 06 
                Console.WriteLine("Khai Bao Thong Tin Ca Nhan: ");
                Console.Write("Nhap ho ten: ");
                string hoTen = Console.ReadLine();
                Console.Write("Nhap tuoi: ");
                int tuoi = int.Parse(Console.ReadLine());
                Console.Write("Nhap diem tb: ");
                double diemTB = Convert.ToDouble(Console.ReadLine());
                int namSinh = 2026 - tuoi;
                int tuoiTuongLai = tuoi + 5;
                Console.WriteLine("Ho Ten: " + hoTen + " - Tuoi: " + tuoi + " - Diem Trung Binh: " + diemTB + " - Nam Sinh: " + namSinh + " - Tuoi tuong lai: " + tuoiTuongLai);
                //TryParse
                Console.Write("nhap 1 so nguyen: ");
                string chuoiNhap = Console.ReadLine();
                bool hopLe = int.TryParse(chuoiNhap, out int ketQua);
                Console.WriteLine("Ep kieu thanh cong: " + hopLe);
                Console.WriteLine("Gia trị nhan duoc: " + ketQua);
            }
    }
}
