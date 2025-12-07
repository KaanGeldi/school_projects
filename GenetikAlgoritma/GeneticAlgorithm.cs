using System;
using System.Collections.Generic;
using System.Linq;

namespace _223301047_Genetik_Algoritma
{
    internal class GeneticAlgorithm
    {
        private int populationSize;
        private double crossoverRate;
        private double mutationRate;
        private int generations;
        private int elitismCount;
        private List<Kromozom> population;
        private Random random;

        public Kromozom BestIndividual { get; private set; }
        public List<double> FitnessHistory { get; private set; } 

        public GeneticAlgorithm(int populationSize, double crossoverRate, double mutationRate, int elitismCount, int generations)
        {
            this.populationSize = populationSize;
            this.crossoverRate = crossoverRate;
            this.mutationRate = mutationRate;
            this.elitismCount = elitismCount;
            this.generations = generations;
            this.random = new Random();
            this.population = new List<Kromozom>();
            this.FitnessHistory = new List<double>(); 
        }

        public void InitializePopulation()
        {
            population.Clear();
            for (int i = 0; i < populationSize; i++)
            {
                population.Add(new Kromozom());
            }
        }

        public void Run()
        {
            InitializePopulation();
            if (population == null || population.Count == 0)
            {
                throw new Exception("Popülasyon boş veya null!");
            }

            for (int gen = 0; gen < generations; gen++)
            {
                population = population.OrderBy(ind => ind.Fitness).ToList();
                BestIndividual = population[0]; 
                FitnessHistory.Add(BestIndividual.Fitness); 

                List<Kromozom> newPopulation = population.Take(elitismCount).ToList(); 
                while (newPopulation.Count < populationSize)
                {
                    Kromozom parent1 = TournamentSelection();
                    Kromozom parent2 = TournamentSelection();
                    Kromozom child = Crossover(parent1, parent2); 
                    Mutate(child);
                    child.CalculateFitness(); 
                    newPopulation.Add(child);
                }
                population = newPopulation;
            }
            BestIndividual = population.OrderBy(ind => ind.Fitness).First();
            Console.WriteLine($"Son BestIndividual - X: {BestIndividual.X:G}, Y: {BestIndividual.Y:G}, Fitness: {BestIndividual.Fitness:G}");
        }

        private Kromozom TournamentSelection()
        {
            Kromozom best = null;
            for (int i = 0; i < 3; i++)
            {
                Kromozom candidate = population[random.Next(population.Count)];
                if (best == null || candidate.Fitness < best.Fitness)
                {
                    best = candidate;
                }
            }
            return best;
        }

        private Kromozom Crossover(Kromozom parent1, Kromozom parent2)
        {
         

            double alpha = random.NextDouble();
            Kromozom offspring = new Kromozom
            {
                X = MutateLimit(alpha * parent1.X + (1 - alpha) * parent2.X, -15, 5),
                Y = MutateLimit(alpha * parent1.Y + (1 - alpha) * parent2.Y, -3, 3)
            };
            offspring.CalculateFitness();
            return offspring;
        }

        private void Mutate(Kromozom individual)
        {
            
                individual.X += (random.NextDouble() - 0.5) * 1.0; 
                individual.Y += (random.NextDouble() - 0.5) * 1.0;
                individual.X = MutateLimit(individual.X, -15, 5);
                individual.Y = MutateLimit(individual.Y, -3, 3);
                individual.CalculateFitness();
            
        }

        private double MutateLimit(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}