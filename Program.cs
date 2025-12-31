using E__commerce;
using ECommerce;

class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("==============\tWelcome to E commerce web\t================");

        Console.WriteLine("Enter User name :- ");
        String user=Console.ReadLine();

        Console.WriteLine("Enter PassWord :-");
        String pass = Console.ReadLine();
        Console.WriteLine("\n\tHELLO  " +user+"\n");

        SwitchClass switchClass = new SwitchClass();
        switchClass.loop();
    }

}