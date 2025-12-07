using System;

namespace ABC_WindowsFormsApp
{
    public class Bee
    {
        public double[] Position { get; set; }
        public double Fitness { get; set; }
        public int Trial { get; set; }

        public Bee(int dimension)
        {
            Position = new double[dimension];
            Trial = 0;
        }
    }
}