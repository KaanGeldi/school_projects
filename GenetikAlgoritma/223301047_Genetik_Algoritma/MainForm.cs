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
        private PictureBox pictureBox; // PictureBox nesnesi

        public MainForm()
        {
            InitializeComponent(); // Bu metod, MainForm.designer.cs tarafından oluşturulur ve kontrolleri başlatır.
            InitializePictureBox(); // Resim eklemek için bu metodu çağırıyoruz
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
                // Kullanıcıdan parametreleri al
                int populationSize = int.Parse(txtPopulationSize.Text);
                double crossoverRate = double.Parse(txtCrossoverRate.Text);
                double mutationRate = double.Parse(txtMutationRate.Text);
                int elitismCount = int.Parse(txtElitismCount.Text); // Seçkinlik adedini alıyoruz
                int generationCount = int.Parse(txtGenerationCount.Text);

                // Genetik algoritmayı başlat
                ga = new GeneticAlgorithm(populationSize, crossoverRate, mutationRate, elitismCount, generationCount);

                // Algoritmayı çalıştır
                ga.Run();

                // Sonuçları göster
                lblResult.Text = $"En İyi Çözüm:\nX: {ga.BestIndividual.X}\nY: {ga.BestIndividual.Y}\nFitness: {ga.BestIndividual.Fitness}";

                // Yakınsama grafiğini çiz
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

            // GeneticAlgorithm sınıfındaki FitnessHistory listesini kullanıyoruz
            for (int i = 0; i < ga.FitnessHistory.Count; i++)
            {
                series.Points.AddXY(i + 1, ga.FitnessHistory[i]);
            }

            chartConvergence.Series.Add(series);
            chartConvergence.ChartAreas[0].AxisX.Title = "Jenerasyon";
            chartConvergence.ChartAreas[0].AxisY.Title = "Fitness Değeri";
            chartConvergence.ChartAreas[0].AxisX.Minimum = 1;
            chartConvergence.ChartAreas[0].AxisX.Maximum = ga.FitnessHistory.Count;

            chartConvergence.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 17, FontStyle.Bold); // X ekseni
            chartConvergence.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 17, FontStyle.Bold); // Y ekseni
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
    }
}
