using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _223301047_Genetik_Algoritma
{
    internal class Individual
    {

        public static Random random = new Random(); // Statik Random nesnesi
        public double X { get; set; }
        public double Y { get; set; }
        public double Fitness { get; private set; }

        public const double X_MIN = -15;
        public const double X_MAX = -5;
        public const double Y_MIN = -3;
        public const double Y_MAX = 3;

        public Individual()
        {
            X = random.NextDouble() * (X_MAX - X_MIN) + X_MIN;
            Y = random.NextDouble() * (Y_MAX - Y_MIN) + Y_MIN;
            CalculateFitness();
        }

        public Individual(double x, double y)
        {
            X = Math.Max(X_MIN, Math.Min(X_MAX, x));
            Y = Math.Max(Y_MIN, Math.Min(Y_MAX, y));
            CalculateFitness();
        }

        public void CalculateFitness()
        {
            Fitness = Function.Evaluate(X, Y);
        }
    }
}
