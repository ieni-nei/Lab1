using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public static class PerfectNumberService
    {
        // перевіряє число на досконалість
        public static bool isPerfect(int m)
        {
            if (m < 2)
                return false;

            int sum = 1;

            // шукає дільники аж до m/2
            for (int i = 2; i <= m / 2; i++)
            {
                if (m % i == 0)
                    sum += i;
            }

            return sum == m;
        }

        // повертає список досконалих чисел, що менші від n
        public static List<int> getPerfectNumbers(int n)
        {
            List<int> result = new List<int>();

            for (int i = 2; i < n; i++)
            {
                if (isPerfect(i))
                    result.Add(i);
            }

            return result;
        }
    }
}

