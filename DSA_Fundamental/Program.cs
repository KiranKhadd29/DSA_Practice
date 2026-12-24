using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Fundamental
{
    class Program
    {
        static void Main(string[] args)
        {
            InputOutput io = new InputOutput();
            //io.DisplayName();

            LinearSerachForNotation ls = new LinearSerachForNotation();
            int[] arr = { 10, 5, 30, 40, 80 };
            int n = 5;
            Console.WriteLine(ls.Search(arr, n, 10));
            Console.WriteLine(ls.Search(arr, n, 75));

            Console.ReadLine();
        }
    }
}
