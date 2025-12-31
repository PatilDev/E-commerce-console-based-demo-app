using System;
using System.Collections.Generic;
using System.Text;

namespace E__commerce
{
    class Electronics
    {
        public void ShowElectronics()
        {
            Console.WriteLine("\nEnter choice");
            Console.WriteLine("1 :- Mobile");
            Console.WriteLine("2 :- Laptop");
            Console.WriteLine("3 :- Headphones");
            Console.WriteLine("4 :- TV");

            int ch = Convert.ToInt32(Console.ReadLine());

            if (ch == 1)
                Console.WriteLine("---- Mobile ----");
            else if (ch == 2)
                Console.WriteLine("---- Laptop ----");
            else if (ch == 3)
                Console.WriteLine("---- Headphones ----");
            else if (ch == 4)
                Console.WriteLine("---- TV ----");
            else
                Console.WriteLine("Enter valid number");
        }
    }
}
