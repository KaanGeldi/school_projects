using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace _223301047_Genetik_Algoritma
{
    public partial class MainForm : Form
    {
        private GeneticAlgorithm ga;
        private PictureBox pictureBox; 

        public MainForm()
        {
            InitializeComponent(); 
            InitializePictureBox(); 
        }

       
        private void InitializePictureBox()
        {
            
            pictureBox = new PictureBox();
            
           
            pictureBox.Image = Image.FromFile("C:\\Users\\Fenerbahce\\Desktop\\2a52a2b7-57e2-4103-b8a1-d2dffc7cc61f.jpg");

            
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            
          pictureBox.Size = new System.Drawing.Size(450, 80);  

            
            pictureBox.Location = new System.Drawing.Point(25, 50); 
            
            this.Controls.Add(pictureBox);
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                
                int populationSize = int.Parse(txtPopulationSize.Text);
                double crossoverRate = double.Parse(txtCrossoverRate.Text);
                double mutationRate = double.Parse(txtMutationRate.Text);
                int elitismCount = int.Parse(txtElitismCount.Text); 
                int generationCount = int.Parse(txtGenerationCount.Text);

               
                ga = new GeneticAlgorithm(populationSize, crossoverRate, mutationRate, elitismCount, generationCount);

               
                ga.Run();

                
                lblResult.Text = $"En İyi Çözüm:\nX: {ga.BestIndividual.X}\nY: {ga.BestIndividual.Y}\nFitness: {ga.BestIndividual.Fitness}";

               
                DrawConvergenceGraph();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawConvergenceGraph()
        {
            chartConvergence.Series.Clear();
            var series = new Series("Fitness")
            {
                ChartType = SeriesChartType.Line
            };

           
            for (int i = 0; i < ga.FitnessHistory.Count; i++)
            {
                series.Points.AddXY(i + 1, ga.FitnessHistory[i]);
            }

            chartConvergence.Series.Add(series);
            chartConvergence.ChartAreas[0].AxisX.Title = "Jenerasyon";
            chartConvergence.ChartAreas[0].AxisY.Title = "Fitness Değeri";
            chartConvergence.ChartAreas[0].AxisX.Minimum = 1;
            chartConvergence.ChartAreas[0].AxisX.Maximum = ga.FitnessHistory.Count;

            chartConvergence.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 17, FontStyle.Bold);
            chartConvergence.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 17, FontStyle.Bold); 
        }

        private void chartConvergence_Click(object sender, EventArgs e)
        {

        }

        private void lblGenerationCount_Click(object sender, EventArgs e)
        {

        }

        private void lblPopulationSize_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
