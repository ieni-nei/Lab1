using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public static class ArrayFilterService
    {
        // повертає новий масив з елементами, що закінчуюються на число k
        public static int[] filterByLastDigit(int[] sourceArray, int k)
        {
            List<int> result = new List<int>();

            foreach (int number in sourceArray)
            {
                if (number % 10 == k)
                    result.Add(number);
            }

            return result.ToArray();
        }
    }
}

