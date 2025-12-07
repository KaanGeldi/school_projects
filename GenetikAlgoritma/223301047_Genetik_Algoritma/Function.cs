using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _223301047_Genetik_Algoritma
{
    internal class Function
    {
        public static double Evaluate(double x, double y)
        {
            // f(x, y) = 100 * sqrt(|y - 0.01 * x^2|) + 0.01 * |x + 10|
            double term1 = 100 * Math.Sqrt(Math.Abs(y - 0.01 * x * x));
            double term2 = 0.01 * Math.Abs(x + 10);
            return term1 + term2;
        }


    }
}
