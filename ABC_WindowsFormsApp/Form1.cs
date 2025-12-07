using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ABC_WindowsFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int colonySize = int.Parse(txtColonySize.Text);
            int dimension = int.Parse(txtDimension.Text);
            int limit = int.Parse(txtLimit.Text);
            int maxIter = int.Parse(txtIterations.Text);
            double lower = double.Parse(txtLower.Text);
            double upper = double.Parse(txtUpper.Text);

            ABCAlgorithm abc = new ABCAlgorithm(colonySize, dimension, limit, maxIter, lower, upper, Sphere);
            abc.Run();

            txtBestFitness.Text = abc.BestBee.Fitness.ToString("F4");
            txtBestSolution.Text = string.Join(", ", abc.BestBee.Position);

            chart1.Series[0].Points.Clear();
            for (int i = 0; i < abc.BestFitnessOverTime.Count; i++)
                chart1.Series[0].Points.AddXY(i, abc.BestFitnessOverTime[i]);
        }

        private double Sphere(double[] x)
        {
            double sum = 0;
            foreach (double val in x)
                sum += val * val;
            return sum;
        }
    }
}