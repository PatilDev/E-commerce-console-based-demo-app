using System;

namespace E__commerce
{
    class Clothes
    {
        public void ShowClothes()
        {
            Console.WriteLine("Enter 1 for Mens");
            Console.WriteLine("Enter 2 for Womens");

            int type = Convert.ToInt32(Console.ReadLine());

            if (type == 1)
            {
                Console.WriteLine("Welcome to Mens Section");
            }
            else if (type == 2)
            {
                Console.WriteLine("Welcome to Womens Section");
            }
            else
            {
                Console.WriteLine("Invalid section choice");
                return;
            }

            Console.WriteLine("\nEnter choice");
            Console.WriteLine("1 :- Shirts");
            Console.WriteLine("2 :- T-shirt");
            Console.WriteLine("3 :- Shoes");
            Console.WriteLine("4 :- Jackets");

            int ch = Convert.ToInt32(Console.ReadLine());

            if (ch == 1)
                Console.WriteLine("---- Shirts ----");
            else if (ch == 2)
                Console.WriteLine("---- T-shirt ----");
            else if (ch == 3)
                Console.WriteLine("---- Shoes ----");
            else if (ch == 4)
                Console.WriteLine("---- Jackets ----");
            else
                Console.WriteLine("Enter valid number");
        }
    
    }
}

