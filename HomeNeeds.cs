using System;
using System.Collections.Generic;
using System.Text;

namespace E__commerce
{
    internal class HomeNeeds
    {
        public void ShowHomeNeeds()
        {
            Console.WriteLine("\nEnter choice");
            Console.WriteLine("1 :- Grocery");
            Console.WriteLine("2 :- Kitchen Items");
            Console.WriteLine("3 :- Furniture");
            Console.WriteLine("4 :- Cleaning Items");

            int ch = Convert.ToInt32(Console.ReadLine());

            if (ch == 1)
                Console.WriteLine("---- Grocery ----");
            else if (ch == 2)

                Console.WriteLine("---- Kitchen Items ----");
            else if (ch == 3)
                Console.WriteLine("---- Furniture ----");
            else if (ch == 4)
                Console.WriteLine("---- Cleaning Items ----");
            else
                Console.WriteLine("Enter valid number");
        }
    }
}
