using ECommerce;


namespace E__commerce
{
    class SwitchClass
    {
        public void loop() {
            Choice c1 = new Choice();
            c1.EnterChoice();
            Console.WriteLine("\nENTER YOUR CHOICE :- ");
            int ch = Convert.ToInt32(Console.ReadLine());

            switch (ch)
            {
                case 1:
                    Clothes clothes = new Clothes();
                    clothes.ShowClothes();
                    loop();
                    break;

                case 2:
                    Electronics electronics = new Electronics();
                    electronics.ShowElectronics();
                    loop();
                    break;

                case 3:
                    Cosmetics cosmetics = new Cosmetics();
                    cosmetics.ShowCosmetics();
                    loop();
                    break;

                case 4:
                    HomeNeeds home = new HomeNeeds();
                    home.ShowHomeNeeds();
                    loop();
                    break;

                default:
                    Console.WriteLine("Enter Valid number");
                    break;
            }
        }
    }

    }

