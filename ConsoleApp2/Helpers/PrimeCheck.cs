using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Helpers
{
    public class PrimeCheck
    {
        // Returns true if number is prime
        public static bool IsPrime(int n)
        {
            if (n <= 1) return false;           // 0 and 1 are not prime
            if (n == 2) return true;            // 2 is prime
            if (n % 2 == 0) return false;       // even numbers >2 are not prime

            int limit = (int)Math.Sqrt(n);
            for (int i = 3; i <= limit; i += 2) // test only odd divisors
            {
                if (n % i == 0) return false;
            }
            return true;
        }

        static void Main0()
        {
            int[] tests = { -5, 0, 1, 2, 3, 4, 17, 18, 19, 97 };
            foreach (var t in tests)
            {
                Console.WriteLine($"{t} => {(IsPrime(t) ? "Prime" : "Not prime")}");
            }
        }
    }
}
