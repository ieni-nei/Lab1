using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public class TriangleCalculator
    {
        // структура для повернення результатів
        public struct TriangleAngles
        {
            public double alphaRad;
            public double betaRad;
            public double gammaRad;

            public double alphaDeg;
            public double betaDeg;
            public double gammaDeg;
        }

        public static TriangleAngles calculateAngles(double a, double b, double c)
        {
            // перевірка існування трикутника
            if (a + b <= c || a + c <= b || b + c <= a)
                throw new Exception("Трикутник не існує.");

            TriangleAngles result;

            // радіани
            result.alphaRad = Math.Acos((b * b + c * c - a * a) / (2 * b * c));
            result.betaRad = Math.Acos((a * a + c * c - b * b) / (2 * a * c));
            result.gammaRad = Math.Acos((a * a + b * b - c * c) / (2 * a * b));

            // градуси
            result.alphaDeg = result.alphaRad * 180 / Math.PI;
            result.betaDeg = result.betaRad * 180 / Math.PI;
            result.gammaDeg = result.gammaRad * 180 / Math.PI;

            return result;
        }
    }
}
