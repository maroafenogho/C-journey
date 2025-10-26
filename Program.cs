using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //long bigNumber = 90909090L;
            //Console.WriteLine(bigNumber);
            //Console.WriteLine(int.MaxValue);
            //Console.WriteLine(long.MaxValue);
            //Console.WriteLine(decimal.MaxValue);
            //Console.WriteLine(double.MaxValue);
            //Console.WriteLine(float.MaxValue);

            Console.Write("Welcome to Console App.\nPlease enter a number: ");
            ////Console.Write("Welcome to Console App.\nPlease enter your name: ");
            int number = Convert.ToInt32(Console.ReadLine());
            ////string userName = Console.ReadLine();

            //for(int i = 1; i<=12; i++)
            //{
            //    Console.WriteLine($"{i} x {number} = {i*number} ");

            //}
            bool divisibleByThree, divisibleByFive = false;

            for (int i = 1; i <= number; i++)
            {
                divisibleByThree = i % 3 == 0; divisibleByFive = i % 5 == 0;
                
                if (divisibleByThree&&divisibleByFive)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else
                if (divisibleByThree)
                {
                    Console.WriteLine("Fizz");
                }
                else
                if (divisibleByFive)
                {
                    Console.WriteLine("Buzz");
                }
                else { 
                    Console.WriteLine(i);
            }
            }

            //bool success = true;
            //while (success) {
            //    Console.Write("Please enter your age: ");
            //    string age = Console.ReadLine();
            //    int num = 0;
            //    bool parseSuccess = int.TryParse(age, out num);
            //    if (parseSuccess)
            //    {
            //        success = false;
            //        Console.WriteLine($"Hi {userName}. Welcome aboard.");
            //    }
            //}


            //    else
            //    {
            //        Console.WriteLine($"Hey {userName}, welcome to the all-rounder program.");
            //    }

            //Console.Write("Enter day of the week: ");
            //string day = Console.ReadLine().ToLower();

            //switch (day)
            //{
            //    case "monday": Console.WriteLine($"{day}s are amazing");
            //        break;
            //    case "tuesday":
            //        Console.WriteLine($"{day}s are cool");
            //        break;
            //    case "wednesday":
            //        Console.WriteLine($"{day}s are funky");
            //        break;
            //    case "thursday":
            //        Console.WriteLine($"{day}s are relaxing");
            //        break;

            //    case "friday":
            //        Console.WriteLine($"The weekend is almost here. YAY!!!");
            //        break;
            //    default: Console.
            //            WriteLine("Enjoy the weekend");
            //        break;
            //}
            Console.ReadLine();

            //for (int i = 0; i < 100000; i++)
            //{
            //    Console.WriteLine(i);
            //}
            //int i = 0;
            //while (i<10)
            //{ 
            //    Console.WriteLine("Oya na");
            //    i++;
            //}

            //double money = -10D / 3D;

            //Console.WriteLine(string.Format("{0:0.##}", money));
            //Console.WriteLine(money.ToString("C"));
            //Console.WriteLine(money.ToString("C", CultureInfo.CreateSpecificCulture("en-GB")));


        }
    }
}



/// Data types
/// int number = 123;
/// 
/// longs are used for large numbers and can be written with an accompanying L for int64. Without it, it is an int32
/// long bigNumber = 1234567890L;
/// doubles require you to add a D in from to numbers with decimals
/// float require a trailing f while decimals require an m.

