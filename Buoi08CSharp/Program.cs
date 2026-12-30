using System.Runtime.Intrinsics.X86;

namespace Buoi08CSharp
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
                    Program.Run();
                    break;
                case 2:
                    Bai_tap_van_dung.Run();
                    break;
                case 3:
                    bai_tap_nang_cao.Run();
                    break;
                default:
                    Console.WriteLine("Khong co bai nay!");
                    break;
            }
        }
        public static void Run()
        {
            // Ph-Quân Buoi 08
            Console.Write("Nhap a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhap b: ");
            int b = int.Parse(Console.ReadLine());
            double kQua = Math.Pow(a, b);
            Console.WriteLine("Chia nguyen: " + (a / b));
            Console.WriteLine("Chia Thuc: " + ((double)a / b));
            Console.WriteLine("Phan du: " + (a % b));
            Console.WriteLine("Luy thua: " + Math.Pow(a, b));
            Console.WriteLine("a lon hon b: " + (a > b));
            Console.WriteLine("a bang b: " + (a == b));
            Console.WriteLine("a la so chan: " + (a % 2 == 0));
            int x = 10;
            x += 5;
            x -= 3;
            x++;
            x *= 2;
            Console.WriteLine("ket qua cua x tung phep tinh: " + x);
        }       
    }
}
