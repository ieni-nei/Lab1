using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public static class NumberChecker
    {
        // повертає true якщо N парне, двоцифрове  число
        public static bool isEvenTwoDigit(int n)
        {
            bool isTwoDigit = Math.Abs(n) >= 10 && Math.Abs(n) <= 99;
            bool isEven = n % 2 == 0;

            return isTwoDigit && isEven;
        }
    }
}

