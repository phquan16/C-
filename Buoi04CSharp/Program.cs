namespace Buoi04CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ph_Quan, buổi 04: biến, hằng(const) và kiểu dữ liệu mạnh
            string hoTen = "Ph-Quân";
            int tuoi = 16;
            double diemTB = 8.6;
            bool dangHoc = true;
            char xepLoai = 'A';
            const int NAM_HIEN_TAI = 2006;
            Console.WriteLine(hoTen + "- Tuoi:" + tuoi + "- Diem TB:" + diemTB + "- Con hoc khong:" + dangHoc + "- Xep hang" + xepLoai);
            int namSinh = NAM_HIEN_TAI - tuoi;
            Console.WriteLine("Nam sinh:" +  namSinh);
            Console.WriteLine("Hello, World!");
        }
    }
}
