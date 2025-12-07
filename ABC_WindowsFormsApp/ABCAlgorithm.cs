using System;
using System.Collections.Generic;
using System.Linq;

namespace ABC_WindowsFormsApp
{
    public class ABCAlgorithm
    {
        private int colonySize;
        private int dimension;
        private int limit;
        private int maxIterations;
        private double lowerBound;
        private double upperBound;

        private Bee[] bees;
        private Random rnd;
        public List<double> BestFitnessOverTime { get; private set; }
        public Bee BestBee { get; private set; }

        public Func<double[], double> ObjectiveFunction;

        public ABCAlgorithm(int colonySize, int dimension, int limit, int maxIterations, double lowerBound, double upperBound, Func<double[], double> objFunc)
        {
            this.colonySize = colonySize;
            this.dimension = dimension;
            this.limit = limit;
            this.maxIterations = maxIterations;
            this.lowerBound = lowerBound;
            this.upperBound = upperBound;
            this.ObjectiveFunction = objFunc;
            rnd = new Random();
            bees = new Bee[colonySize];
            BestFitnessOverTime = new List<double>();
        }

        public void Initialize()
        {
            for (int i = 0; i < colonySize; i++)
            {
                bees[i] = new Bee(dimension);
                for (int j = 0; j < dimension; j++)
                    bees[i].Position[j] = lowerBound + rnd.NextDouble() * (upperBound - lowerBound);

                bees[i].Fitness = ObjectiveFunction(bees[i].Position);
            }
            BestBee = bees.OrderBy(b => b.Fitness).First();
        }

        public void Run()
        {
            Initialize();
            for (int iter = 0; iter < maxIterations; iter++)
            {
                EmployedBeesPhase();
                OnlookerBeesPhase();
                ScoutBeesPhase();
                UpdateBestSolution();
                BestFitnessOverTime.Add(BestBee.Fitness);
            }
        }

        private void EmployedBeesPhase()
        {
            for (int i = 0; i < colonySize; i++)
            {
                int k = rnd.Next(dimension);
                int j = rnd.Next(colonySize);
                while (j == i) j = rnd.Next(colonySize);

                double[] newPos = (double[])bees[i].Position.Clone();
                newPos[k] = bees[i].Position[k] + (rnd.NextDouble() - 0.5) * 2 * (bees[i].Position[k] - bees[j].Position[k]);
                newPos[k] = Math.Max(lowerBound, Math.Min(upperBound, newPos[k]));

                double newFitness = ObjectiveFunction(newPos);
                if (newFitness < bees[i].Fitness)
                {
                    bees[i].Position = newPos;
                    bees[i].Fitness = newFitness;
                    bees[i].Trial = 0;
                }
                else
                {
                    bees[i].Trial++;
                }
            }
        }

        private void OnlookerBeesPhase()
        {
            double sumFitness = bees.Sum(b => 1.0 / (1 + b.Fitness));
            for (int t = 0; t < colonySize; t++)
            {
                double r = rnd.NextDouble();
                double probSum = 0.0;
                for (int i = 0; i < colonySize; i++)
                {
                    probSum += (1.0 / (1 + bees[i].Fitness)) / sumFitness;
                    if (r <= probSum)
                    {
                        int k = rnd.Next(dimension);
                        int j = rnd.Next(colonySize);
                        while (j == i) j = rnd.Next(colonySize);

                        double[] newPos = (double[])bees[i].Position.Clone();
                        newPos[k] = bees[i].Position[k] + (rnd.NextDouble() - 0.5) * 2 * (bees[i].Position[k] - bees[j].Position[k]);
                        newPos[k] = Math.Max(lowerBound, Math.Min(upperBound, newPos[k]));

                        double newFitness = ObjectiveFunction(newPos);
                        if (newFitness < bees[i].Fitness)
                        {
                            bees[i].Position = newPos;
                            bees[i].Fitness = newFitness;
                            bees[i].Trial = 0;
                        }
                        else
                        {
                            bees[i].Trial++;
                        }
                        break;
                    }
                }
            }
        }

        private void ScoutBeesPhase()
        {
            for (int i = 0; i < colonySize; i++)
            {
                if (bees[i].Trial >= limit)
                {
                    for (int j = 0; j < dimension; j++)
                        bees[i].Position[j] = lowerBound + rnd.NextDouble() * (upperBound - lowerBound);
                    bees[i].Fitness = ObjectiveFunction(bees[i].Position);
                    bees[i].Trial = 0;
                }
            }
        }

        private void UpdateBestSolution()
        {
            Bee currentBest = bees.OrderBy(b => b.Fitness).First();
            if (currentBest.Fitness < BestBee.Fitness)
                BestBee = currentBest;
        }
    }
}