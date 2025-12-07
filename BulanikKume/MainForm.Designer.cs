namespace _223301047_Kaan_Geldi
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHassaslik = new System.Windows.Forms.TextBox();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.txtKirlilik = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.chartHassaslik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartMiktar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartKirlilik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDonusHizi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSure = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDeterjan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dataGridViewKurallar = new System.Windows.Forms.DataGridView();
            this.lblDonusHizi = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblDeterjan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartHassaslik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMiktar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKirlilik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDonusHizi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDeterjan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKurallar)).BeginInit();
            this.SuspendLayout();
           
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hassaslık (0-10):";
           
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Miktar (0-10):";
             
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Kirlilik (0-10):";
           
            this.txtHassaslik.Location = new System.Drawing.Point(90, 12);
            this.txtHassaslik.Name = "txtHassaslik";
            this.txtHassaslik.Size = new System.Drawing.Size(100, 20);
            this.txtHassaslik.TabIndex = 3;
            this.txtHassaslik.Text = "0";
            
            this.txtMiktar.Location = new System.Drawing.Point(90, 42);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(100, 20);
            this.txtMiktar.TabIndex = 4;
            this.txtMiktar.Text = "0";
           
            this.txtKirlilik.Location = new System.Drawing.Point(90, 72);
            this.txtKirlilik.Name = "txtKirlilik";
            this.txtKirlilik.Size = new System.Drawing.Size(100, 20);
            this.txtKirlilik.TabIndex = 5;
            this.txtKirlilik.Text = "0";
            
            this.btnGuncelle.Location = new System.Drawing.Point(90, 102);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(100, 30);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.Guncelle_Click);
          
            this.chartHassaslik.Location = new System.Drawing.Point(12, 150);
            this.chartHassaslik.Name = "chartHassaslik";
            this.chartHassaslik.Size = new System.Drawing.Size(300, 150);
            this.chartHassaslik.TabIndex = 7;
           
            this.chartMiktar.Location = new System.Drawing.Point(12, 310);
            this.chartMiktar.Name = "chartMiktar";
            this.chartMiktar.Size = new System.Drawing.Size(300, 150);
            this.chartMiktar.TabIndex = 8;
            
            this.chartKirlilik.Location = new System.Drawing.Point(12, 470);
            this.chartKirlilik.Name = "chartKirlilik";
            this.chartKirlilik.Size = new System.Drawing.Size(300, 150);
            this.chartKirlilik.TabIndex = 9;
           
            this.chartDonusHizi.Location = new System.Drawing.Point(330, 150);
            this.chartDonusHizi.Name = "chartDonusHizi";
            this.chartDonusHizi.Size = new System.Drawing.Size(300, 150);
            this.chartDonusHizi.TabIndex = 10;
           
            this.chartSure.Location = new System.Drawing.Point(330, 310);
            this.chartSure.Name = "chartSure";
            this.chartSure.Size = new System.Drawing.Size(300, 150);
            this.chartSure.TabIndex = 11;
           
            this.chartDeterjan.Location = new System.Drawing.Point(330, 470);
            this.chartDeterjan.Name = "chartDeterjan";
            this.chartDeterjan.Size = new System.Drawing.Size(300, 150);
            this.chartDeterjan.TabIndex = 12;
            
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewKurallar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewKurallar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewKurallar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewKurallar.Location = new System.Drawing.Point(650, 12);
            this.dataGridViewKurallar.Name = "dataGridViewKurallar";
            this.dataGridViewKurallar.Size = new System.Drawing.Size(600, 608);
            this.dataGridViewKurallar.TabIndex = 13;
            
            this.lblDonusHizi.AutoSize = true;
            this.lblDonusHizi.Location = new System.Drawing.Point(330, 130);
            this.lblDonusHizi.Name = "lblDonusHizi";
            this.lblDonusHizi.Size = new System.Drawing.Size(70, 13);
            this.lblDonusHizi.TabIndex = 14;
            this.lblDonusHizi.Text = "Dönüş Hızı: 0";
           
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(330, 290);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(41, 13);
            this.lblSure.TabIndex = 15;
            this.lblSure.Text = "Süre: 0";
           
            this.lblDeterjan.AutoSize = true;
            this.lblDeterjan.Location = new System.Drawing.Point(330, 450);
            this.lblDeterjan.Name = "lblDeterjan";
            this.lblDeterjan.Size = new System.Drawing.Size(59, 13);
            this.lblDeterjan.TabIndex = 16;
            this.lblDeterjan.Text = "Deterjan: 0";
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 641);
            this.Controls.Add(this.lblDeterjan);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblDonusHizi);
            this.Controls.Add(this.dataGridViewKurallar);
            this.Controls.Add(this.chartDeterjan);
            this.Controls.Add(this.chartSure);
            this.Controls.Add(this.chartDonusHizi);
            this.Controls.Add(this.chartKirlilik);
            this.Controls.Add(this.chartMiktar);
            this.Controls.Add(this.chartHassaslik);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.txtKirlilik);
            this.Controls.Add(this.txtMiktar);
            this.Controls.Add(this.txtHassaslik);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "Bulanık Çamaşır Makinesi Denetleyicisi";
            ((System.ComponentModel.ISupportInitialize)(this.chartHassaslik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMiktar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKirlilik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDonusHizi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDeterjan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKurallar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHassaslik;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.TextBox txtKirlilik;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHassaslik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMiktar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKirlilik;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDonusHizi;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSure;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDeterjan;
        private System.Windows.Forms.DataGridView dataGridViewKurallar;
        private System.Windows.Forms.Label lblDonusHizi;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblDeterjan;
    }
}