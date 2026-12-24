using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_Fundamental
{
    class InputOutput
    {
        public void DisplayName ()
        {
            Console.WriteLine("Enter your first name!");
            string fN = Console.ReadLine();
            Console.WriteLine("Enter your last name!");
            string lN = Console.ReadLine();
            Console.WriteLine("Are you Male or Female? Enter M/F.");
            string mF = Console.ReadLine();

            Console.WriteLine("Good Morning!");
            if (mF == "M")
                Console.WriteLine($"Welcome Mr.{fN} {lN}");

            else if (mF == "F")
                Console.WriteLine($"Welcome Miss.{fN} {lN}");
            else
                Console.WriteLine("Invalid gender input!");
        }
    }
}
