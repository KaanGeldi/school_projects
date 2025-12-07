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
        private List<Individual> population;
        private Random random;

        public Individual BestIndividual { get; private set; }
        public List<double> FitnessHistory { get; private set; } // İlk koddaki gibi fitness tarihçesini ekliyoruz

        public GeneticAlgorithm(int populationSize, double crossoverRate, double mutationRate, int elitismCount, int generations)
        {
            this.populationSize = populationSize;
            this.crossoverRate = crossoverRate;
            this.mutationRate = mutationRate;
            this.elitismCount = elitismCount;
            this.generations = generations;
            this.random = new Random();
            this.population = new List<Individual>();
            this.FitnessHistory = new List<double>(); // Fitness tarihçesini başlatıyoruz
        }

        public void InitializePopulation()
        {
            population.Clear();
            for (int i = 0; i < populationSize; i++)
            {
                population.Add(new Individual());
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
                BestIndividual = population[0]; // Clone metodu gerekmeyebilir, doğrudan atıyoruz
                FitnessHistory.Add(BestIndividual.Fitness); // Fitness tarihçesine ekliyoruz

                List<Individual> newPopulation = population.Take(elitismCount).ToList(); // Elit bireyleri doğrudan alıyoruz
                while (newPopulation.Count < populationSize)
                {
                    Individual parent1 = TournamentSelection();
                    Individual parent2 = TournamentSelection();
                    Individual offspring = Crossover(parent1, parent2); // Tek çocuk üretiyoruz
                    Mutate(offspring);
                    offspring.CalculateFitness(); // Fitness değerini güncelliyoruz
                    newPopulation.Add(offspring);
                }
                population = newPopulation;
            }
            BestIndividual = population.OrderBy(ind => ind.Fitness).First();
            Console.WriteLine($"Son BestIndividual - X: {BestIndividual.X:G}, Y: {BestIndividual.Y:G}, Fitness: {BestIndividual.Fitness:G}");
        }

        private Individual TournamentSelection()
        {
            Individual best = null;
            for (int i = 0; i < 3; i++)
            {
                Individual candidate = population[random.Next(population.Count)];
                if (best == null || candidate.Fitness < best.Fitness)
                {
                    best = candidate;
                }
            }
            return best;
        }

        private Individual Crossover(Individual parent1, Individual parent2)
        {
            if (random.NextDouble() > crossoverRate)
                return new Individual(parent1.X, parent1.Y);

            double alpha = random.NextDouble(); // Rastgele bir ağırlık
            Individual offspring = new Individual
            {
                X = Clamp(alpha * parent1.X + (1 - alpha) * parent2.X, -15, 5),
                Y = Clamp(alpha * parent1.Y + (1 - alpha) * parent2.Y, -3, 3)
            };
            offspring.CalculateFitness();
            return offspring;
        }

        private void Mutate(Individual individual)
        {
            if (random.NextDouble() < mutationRate)
            {
                individual.X += (random.NextDouble() - 0.5) * 1.0; // Mutasyon etkisini artırdık
                individual.Y += (random.NextDouble() - 0.5) * 1.0; // Mutasyon etkisini artırdık
                individual.X = Clamp(individual.X, -15, 5);
                individual.Y = Clamp(individual.Y, -3, 3);
                individual.CalculateFitness();
            }
        }

        private double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}