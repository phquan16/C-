using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buoi08CSharp
{
    internal class bai_tap_nang_cao
    {
        public static void Run()
        {
            Console.Write("Nhap Tuoi: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Thu Thap: ");
            int thuThap = int.Parse(Console.ReadLine());
            Console.Write("Bn co no xau khong: ");
            string noXau = Console.ReadLine();
            Console.WriteLine("ket qua tra lai: " + ((age >= 20 ) && (thuThap >= 8000000) && (noXau == "khong")));
        }
    }
}
