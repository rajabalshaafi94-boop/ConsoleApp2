using ConsoleApp2.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Exams
{
    internal class Exam3
    {
        public static void Main1()
        {
            Console.WriteLine("Please Insert A Number");
            int Num1 = int.Parse(Console.ReadLine());
            int result;
            int x = Num1 % 2;

            Console.Clear();


            if (PrimeCheck.IsPrime(Num1))
            {
                Console.WriteLine("The Multiplication Table Of 0 Is Always 0");

                for (int i = 1; i <= 10; i++)
                {
                    result = Num1 * i;

                    Console.WriteLine(Num1 + " X " + i + " = " + result);

                }


            }

        }

    }
}
