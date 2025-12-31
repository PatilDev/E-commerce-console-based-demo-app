using System;
using System.Collections.Generic;
using System.Text;

namespace E__commerce
{
    class Cosmetics
    {
        public void ShowCosmetics()
        {
            Console.WriteLine("\nEnter choice");
            Console.WriteLine("1 :- Face Cream");
            Console.WriteLine("2 :- Perfume");
            Console.WriteLine("3 :- Lipstick");
            Console.WriteLine("4 :- Shampoo");

            int ch = Convert.ToInt32(Console.ReadLine());

            if (ch == 1)
                Console.WriteLine("---- Face Cream ----");
            else if (ch == 2)
                Console.WriteLine("---- Perfume ----");
            else if (ch == 3)
                Console.WriteLine("---- Lipstick ----");
            else if (ch == 4)
                Console.WriteLine("---- Shampoo ----");
            else
                Console.WriteLine("Enter valid number");
        }
    }

}
