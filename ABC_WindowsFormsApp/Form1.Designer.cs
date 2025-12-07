namespace ABC_WindowsFormsApp
{
    partial class Form1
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
            this.txtColonySize = new System.Windows.Forms.TextBox();
            this.txtDimension = new System.Windows.Forms.TextBox();
            this.txtLimit = new System.Windows.Forms.TextBox();
            this.txtIterations = new System.Windows.Forms.TextBox();
            this.txtLower = new System.Windows.Forms.TextBox();
            this.txtUpper = new System.Windows.Forms.TextBox();
            this.txtBestFitness = new System.Windows.Forms.TextBox();
            this.txtBestSolution = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();

            // txtColonySize
            this.txtColonySize.Location = new System.Drawing.Point(12, 25);
            this.txtColonySize.Name = "txtColonySize";
            this.txtColonySize.Size = new System.Drawing.Size(100, 20);
            this.txtColonySize.TabIndex = 0;
            this.txtColonySize.Text = "30";

            // txtDimension
            this.txtDimension.Location = new System.Drawing.Point(12, 65);
            this.txtDimension.Name = "txtDimension";
            this.txtDimension.Size = new System.Drawing.Size(100, 20);
            this.txtDimension.TabIndex = 1;
            this.txtDimension.Text = "2";

            // txtLimit
            this.txtLimit.Location = new System.Drawing.Point(12, 105);
            this.txtLimit.Name = "txtLimit";
            this.txtLimit.Size = new System.Drawing.Size(100, 20);
            this.txtLimit.TabIndex = 2;
            this.txtLimit.Text = "100";

            // txtIterations
            this.txtIterations.Location = new System.Drawing.Point(12, 145);
            this.txtIterations.Name = "txtIterations";
            this.txtIterations.Size = new System.Drawing.Size(100, 20);
            this.txtIterations.TabIndex = 3;
            this.txtIterations.Text = "200";

            // txtLower
            this.txtLower.Location = new System.Drawing.Point(12, 185);
            this.txtLower.Name = "txtLower";
            this.txtLower.Size = new System.Drawing.Size(100, 20);
            this.txtLower.TabIndex = 4;
            this.txtLower.Text = "-10";

            // txtUpper
            this.txtUpper.Location = new System.Drawing.Point(12, 225);
            this.txtUpper.Name = "txtUpper";
            this.txtUpper.Size = new System.Drawing.Size(100, 20);
            this.txtUpper.TabIndex = 5;
            this.txtUpper.Text = "10";

            // txtBestFitness
            this.txtBestFitness.Location = new System.Drawing.Point(12, 265);
            this.txtBestFitness.Name = "txtBestFitness";
            this.txtBestFitness.ReadOnly = true;
            this.txtBestFitness.Size = new System.Drawing.Size(300, 20);
            this.txtBestFitness.TabIndex = 6;

            // txtBestSolution
            this.txtBestSolution.Location = new System.Drawing.Point(12, 305);
            this.txtBestSolution.Name = "txtBestSolution";
            this.txtBestSolution.ReadOnly = true;
            this.txtBestSolution.Size = new System.Drawing.Size(300, 20);
            this.txtBestSolution.TabIndex = 7;

            // btnStart
            this.btnStart.Location = new System.Drawing.Point(130, 25);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 8;
            this.btnStart.Text = "Başlat";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            // chart1
            this.chart1.Location = new System.Drawing.Point(330, 25);
            this.chart1.Name = "chart1";
            var chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            var series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            series1.ChartArea = "ChartArea1";
            series1.Name = "Fitness";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(400, 300);
            this.chart1.TabIndex = 9;
            this.chart1.Text = "chart1";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 350);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.txtBestSolution);
            this.Controls.Add(this.txtBestFitness);
            this.Controls.Add(this.txtUpper);
            this.Controls.Add(this.txtLower);
            this.Controls.Add(this.txtIterations);
            this.Controls.Add(this.txtLimit);
            this.Controls.Add(this.txtDimension);
            this.Controls.Add(this.txtColonySize);
            this.Name = "Form1";
            this.Text = "Artificial Bee Colony - ABC";
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtColonySize;
        private System.Windows.Forms.TextBox txtDimension;
        private System.Windows.Forms.TextBox txtLimit;
        private System.Windows.Forms.TextBox txtIterations;
        private System.Windows.Forms.TextBox txtLower;
        private System.Windows.Forms.TextBox txtUpper;
        private System.Windows.Forms.TextBox txtBestFitness;
        private System.Windows.Forms.TextBox txtBestSolution;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}