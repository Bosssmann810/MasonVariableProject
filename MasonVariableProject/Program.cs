using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace irrelavent
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string name = "Frankie";
            int hp = 100;
            int sheild = 0;
            string wintext = "YOU WIN";

            Console.WriteLine("      Frankies Treasure Hunt");
            Console.WriteLine("      Press any key to begin");
            Console.ReadKey();

            Console.Clear();
            Console.WriteLine($"{name}     hp: {hp}      sheild: {sheild}");
            Console.WriteLine("Press any key: ");
            Console.ReadKey();

            hp = hp - 20;
    
            Console.Clear();
            Console.WriteLine($"{name}     hp: {hp}      sheild: {sheild}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("A trap got sprung and you where hit... Taken 20 damage");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press any key: ");
            Console.ReadKey();

            sheild += 50;

            Console.Clear();
            Console.WriteLine($"{name}     hp: {hp}      sheild: {sheild}");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("You found a shield... Gained 50 sheild");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press any key: ");
            Console.ReadKey();

            sheild -= 50;
            hp = hp - 40;

            Console.Clear();
            Console.WriteLine($"{name}     hp: {hp}      sheild: {sheild}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Yowch, Struck by lightning... Taken 90 damage");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press any key: ");
            Console.ReadKey();
           

            Console.Clear();
            Console.WriteLine($"{name}     hp: {hp}      sheild: {sheild}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("You found the treasure");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Press any key: ");
            Console.ReadKey();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("{0,15}", wintext, hp);
        }
    }
}
