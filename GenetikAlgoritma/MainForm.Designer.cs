using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;

namespace _223301047_Genetik_Algoritma
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblPopulationSize = new System.Windows.Forms.Label();
            this.txtPopulationSize = new System.Windows.Forms.TextBox();
            this.lblCrossoverRate = new System.Windows.Forms.Label();
            this.txtCrossoverRate = new System.Windows.Forms.TextBox();
            this.lblMutationRate = new System.Windows.Forms.Label();
            this.txtMutationRate = new System.Windows.Forms.TextBox();
            this.lblElitismCount = new System.Windows.Forms.Label();
            this.txtElitismCount = new System.Windows.Forms.TextBox();
            this.lblGenerationCount = new System.Windows.Forms.Label();
            this.txtGenerationCount = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.chartConvergence = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartConvergence)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPopulationSize
            // 
            this.lblPopulationSize.AutoSize = true;
            this.lblPopulationSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPopulationSize.Location = new System.Drawing.Point(27, 173);
            this.lblPopulationSize.Name = "lblPopulationSize";
            this.lblPopulationSize.Size = new System.Drawing.Size(167, 20);
            this.lblPopulationSize.TabIndex = 0;
            this.lblPopulationSize.Text = "Popülasyon Boyutu:";
            this.lblPopulationSize.Click += new System.EventHandler(this.lblPopulationSize_Click);
            // 
            // txtPopulationSize
            // 
            this.txtPopulationSize.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtPopulationSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPopulationSize.Location = new System.Drawing.Point(213, 173);
            this.txtPopulationSize.Name = "txtPopulationSize";
            this.txtPopulationSize.Size = new System.Drawing.Size(100, 22);
            this.txtPopulationSize.TabIndex = 1;
            this.txtPopulationSize.Text = "100";
            // 
            // lblCrossoverRate
            // 
            this.lblCrossoverRate.AutoSize = true;
            this.lblCrossoverRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCrossoverRate.Location = new System.Drawing.Point(27, 205);
            this.lblCrossoverRate.Name = "lblCrossoverRate";
            this.lblCrossoverRate.Size = new System.Drawing.Size(157, 20);
            this.lblCrossoverRate.TabIndex = 2;
            this.lblCrossoverRate.Text = "Çaprazlama Oranı:";
            // 
            // txtCrossoverRate
            // 
            this.txtCrossoverRate.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtCrossoverRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtCrossoverRate.Location = new System.Drawing.Point(213, 205);
            this.txtCrossoverRate.Name = "txtCrossoverRate";
            this.txtCrossoverRate.Size = new System.Drawing.Size(100, 22);
            this.txtCrossoverRate.TabIndex = 3;
            this.txtCrossoverRate.Text = "0.8";
            // 
            // lblMutationRate
            // 
            this.lblMutationRate.AutoSize = true;
            this.lblMutationRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMutationRate.Location = new System.Drawing.Point(27, 240);
            this.lblMutationRate.Name = "lblMutationRate";
            this.lblMutationRate.Size = new System.Drawing.Size(139, 20);
            this.lblMutationRate.TabIndex = 4;
            this.lblMutationRate.Text = "Mutasyon Oranı:";
            // 
            // txtMutationRate
            // 
            this.txtMutationRate.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtMutationRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMutationRate.Location = new System.Drawing.Point(213, 240);
            this.txtMutationRate.Name = "txtMutationRate";
            this.txtMutationRate.Size = new System.Drawing.Size(100, 22);
            this.txtMutationRate.TabIndex = 5;
            this.txtMutationRate.Text = "0.1";
            // 
            // lblElitismCount
            // 
            this.lblElitismCount.AutoSize = true;
            this.lblElitismCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblElitismCount.Location = new System.Drawing.Point(27, 273);
            this.lblElitismCount.Name = "lblElitismCount";
            this.lblElitismCount.Size = new System.Drawing.Size(136, 20);
            this.lblElitismCount.TabIndex = 6;
            this.lblElitismCount.Text = "Seçkinlik Adedi:";
            // 
            // txtElitismCount
            // 
            this.txtElitismCount.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtElitismCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtElitismCount.Location = new System.Drawing.Point(213, 273);
            this.txtElitismCount.Name = "txtElitismCount";
            this.txtElitismCount.Size = new System.Drawing.Size(100, 22);
            this.txtElitismCount.TabIndex = 7;
            this.txtElitismCount.Text = "5";
            // 
            // lblGenerationCount
            // 
            this.lblGenerationCount.AutoSize = true;
            this.lblGenerationCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGenerationCount.Location = new System.Drawing.Point(27, 303);
            this.lblGenerationCount.Name = "lblGenerationCount";
            this.lblGenerationCount.Size = new System.Drawing.Size(158, 20);
            this.lblGenerationCount.TabIndex = 8;
            this.lblGenerationCount.Text = "Jenerasyon Sayısı:";
            this.lblGenerationCount.Click += new System.EventHandler(this.lblGenerationCount_Click);
            // 
            // txtGenerationCount
            // 
            this.txtGenerationCount.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.txtGenerationCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtGenerationCount.Location = new System.Drawing.Point(213, 303);
            this.txtGenerationCount.Name = "txtGenerationCount";
            this.txtGenerationCount.Size = new System.Drawing.Size(100, 22);
            this.txtGenerationCount.TabIndex = 9;
            this.txtGenerationCount.Text = "200";
            // 
            // btnRun
            // 
            this.btnRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRun.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnRun.Image = global::_223301047_Genetik_Algoritma.Properties.Resources.d4af8a08_aa2b_46a1_a2e5_4ee3c4457cc2;
            this.btnRun.Location = new System.Drawing.Point(213, 346);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(100, 30);
            this.btnRun.TabIndex = 10;
            this.btnRun.Text = "Çalıştır";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblResult.Location = new System.Drawing.Point(20, 410);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(327, 25);
            this.lblResult.TabIndex = 11;
            this.lblResult.Text = "Sonuçlar burada gösterilecek.";
            // 
            // chartConvergence
            // 
            this.chartConvergence.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.chartConvergence.BackImage = "C:\\Users\\Fenerbahce\\Desktop\\line_dull_pale_28256_1920x1080.jpg";
            this.chartConvergence.BackSecondaryColor = System.Drawing.SystemColors.InactiveCaption;
            this.chartConvergence.BorderlineColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chartConvergence.ChartAreas.Add(chartArea1);
            this.chartConvergence.Cursor = System.Windows.Forms.Cursors.Cross;
            this.chartConvergence.Location = new System.Drawing.Point(497, 55);
            this.chartConvergence.Name = "chartConvergence";
            this.chartConvergence.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Excel;
            this.chartConvergence.Size = new System.Drawing.Size(450, 500);
            this.chartConvergence.TabIndex = 12;
            this.chartConvergence.Text = "chartConvergence";
            this.chartConvergence.Click += new System.EventHandler(this.chartConvergence_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(27, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 23);
            this.label1.TabIndex = 13;
            this.label1.Text = "PROBLEM";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Tan;
            this.BackgroundImage = global::_223301047_Genetik_Algoritma.Properties.Resources.d4af8a08_aa2b_46a1_a2e5_4ee3c4457cc2;
            this.ClientSize = new System.Drawing.Size(967, 599);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPopulationSize);
            this.Controls.Add(this.txtPopulationSize);
            this.Controls.Add(this.lblCrossoverRate);
            this.Controls.Add(this.txtCrossoverRate);
            this.Controls.Add(this.lblMutationRate);
            this.Controls.Add(this.txtMutationRate);
            this.Controls.Add(this.lblElitismCount);
            this.Controls.Add(this.txtElitismCount);
            this.Controls.Add(this.lblGenerationCount);
            this.Controls.Add(this.txtGenerationCount);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.chartConvergence);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Genetik Algoritma Uygulaması";
            ((System.ComponentModel.ISupportInitialize)(this.chartConvergence)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblPopulationSize;
        private System.Windows.Forms.TextBox txtPopulationSize;
        private System.Windows.Forms.Label lblCrossoverRate;
        private System.Windows.Forms.TextBox txtCrossoverRate;
        private System.Windows.Forms.Label lblMutationRate;
        private System.Windows.Forms.TextBox txtMutationRate;
        private System.Windows.Forms.Label lblElitismCount;
        private System.Windows.Forms.TextBox txtElitismCount;
        private System.Windows.Forms.Label lblGenerationCount;
        private System.Windows.Forms.TextBox txtGenerationCount;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartConvergence;
        private Label label1;
    }
}