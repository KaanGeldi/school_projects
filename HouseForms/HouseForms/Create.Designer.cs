namespace HouseForms
{
    partial class Create
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            roomCountLabel = new Label();
            roomCount = new NumericUpDown();
            floorNOLabel = new Label();
            floorNOTextbox = new TextBox();
            areaLabel = new Label();
            areaTextbox = new TextBox();
            districtLabel = new Label();
            districtBox = new ComboBox();
            homeTypeLabel = new Label();
            homeTypebox = new ComboBox();
            buildDateLabel = new Label();
            buildDateBox = new DateTimePicker();
            homeStatusLabel = new Label();
            saleCheckbox = new RadioButton();
            rentCheckbox = new RadioButton();
            rentPriceLabel = new Label();
            depositLabel = new Label();
            rentPrice = new TextBox();
            depositPrice = new TextBox();
            salesPriceLabel = new Label();
            salesPrice = new TextBox();
            TitleLabel = new Label();
            propertGroup = new GroupBox();
            saleGroup = new GroupBox();
            rentGroup = new GroupBox();
            createBtn = new Button();
            rsltText = new Label();
            ((System.ComponentModel.ISupportInitialize)roomCount).BeginInit();
            propertGroup.SuspendLayout();
            saleGroup.SuspendLayout();
            rentGroup.SuspendLayout();
            SuspendLayout();
            // 
            // roomCountLabel
            // 
            roomCountLabel.AutoSize = true;
            roomCountLabel.Location = new Point(34, 31);
            roomCountLabel.Name = "roomCountLabel";
            roomCountLabel.Size = new Size(64, 15);
            roomCountLabel.TabIndex = 0;
            roomCountLabel.Text = "Oda Sayısı:";
            // 
            // roomCount
            // 
            roomCount.Location = new Point(105, 27);
            roomCount.Name = "roomCount";
            roomCount.Size = new Size(218, 23);
            roomCount.TabIndex = 1;
            // 
            // floorNOLabel
            // 
            floorNOLabel.AutoSize = true;
            floorNOLabel.Location = new Point(17, 59);
            floorNOLabel.Name = "floorNOLabel";
            floorNOLabel.Size = new Size(81, 15);
            floorNOLabel.TabIndex = 2;
            floorNOLabel.Text = "Kat Numarası:";
            // 
            // floorNOTextbox
            // 
            floorNOTextbox.Location = new Point(105, 56);
            floorNOTextbox.Name = "floorNOTextbox";
            floorNOTextbox.Size = new Size(218, 23);
            floorNOTextbox.TabIndex = 3;
            // 
            // areaLabel
            // 
            areaLabel.AutoSize = true;
            areaLabel.Location = new Point(39, 87);
            areaLabel.Name = "areaLabel";
            areaLabel.Size = new Size(59, 15);
            areaLabel.TabIndex = 4;
            areaLabel.Text = "Alan(m2):";
            // 
            // areaTextbox
            // 
            areaTextbox.Location = new Point(105, 87);
            areaTextbox.Name = "areaTextbox";
            areaTextbox.Size = new Size(218, 23);
            areaTextbox.TabIndex = 5;
            // 
            // districtLabel
            // 
            districtLabel.AutoSize = true;
            districtLabel.Location = new Point(61, 119);
            districtLabel.Name = "districtLabel";
            districtLabel.Size = new Size(37, 15);
            districtLabel.TabIndex = 6;
            districtLabel.Text = "Semt:";
            // 
            // districtBox
            // 
            districtBox.FormattingEnabled = true;
            districtBox.Location = new Point(105, 119);
            districtBox.Name = "districtBox";
            districtBox.Size = new Size(218, 23);
            districtBox.TabIndex = 7;
            // 
            // homeTypeLabel
            // 
            homeTypeLabel.AutoSize = true;
            homeTypeLabel.Location = new Point(49, 155);
            homeTypeLabel.Name = "homeTypeLabel";
            homeTypeLabel.Size = new Size(49, 15);
            homeTypeLabel.TabIndex = 11;
            homeTypeLabel.Text = "Ev Türü:";
            // 
            // homeTypebox
            // 
            homeTypebox.FormattingEnabled = true;
            homeTypebox.Location = new Point(105, 152);
            homeTypebox.Name = "homeTypebox";
            homeTypebox.Size = new Size(218, 23);
            homeTypebox.TabIndex = 12;
            // 
            // buildDateLabel
            // 
            buildDateLabel.AutoSize = true;
            buildDateLabel.Location = new Point(12, 192);
            buildDateLabel.Name = "buildDateLabel";
            buildDateLabel.Size = new Size(86, 15);
            buildDateLabel.TabIndex = 13;
            buildDateLabel.Text = "Yapılış Zamanı:";
            // 
            // buildDateBox
            // 
            buildDateBox.Location = new Point(105, 186);
            buildDateBox.MaxDate = new DateTime(2024, 12, 31, 0, 0, 0, 0);
            buildDateBox.Name = "buildDateBox";
            buildDateBox.RightToLeft = RightToLeft.No;
            buildDateBox.Size = new Size(218, 23);
            buildDateBox.TabIndex = 14;
            buildDateBox.Value = new DateTime(2024, 5, 26, 0, 0, 0, 0);
            // 
            // homeStatusLabel
            // 
            homeStatusLabel.AutoSize = true;
            homeStatusLabel.Location = new Point(439, 64);
            homeStatusLabel.Name = "homeStatusLabel";
            homeStatusLabel.Size = new Size(56, 15);
            homeStatusLabel.TabIndex = 15;
            homeStatusLabel.Text = "İlan Türü:";
            // 
            // saleCheckbox
            // 
            saleCheckbox.AutoSize = true;
            saleCheckbox.Location = new Point(510, 62);
            saleCheckbox.Name = "saleCheckbox";
            saleCheckbox.Size = new Size(56, 19);
            saleCheckbox.TabIndex = 16;
            saleCheckbox.TabStop = true;
            saleCheckbox.Text = "Satılık";
            saleCheckbox.UseVisualStyleBackColor = true;
            saleCheckbox.CheckedChanged += saleCheckbox_CheckedChanged;
            // 
            // rentCheckbox
            // 
            rentCheckbox.AutoSize = true;
            rentCheckbox.Location = new Point(572, 62);
            rentCheckbox.Name = "rentCheckbox";
            rentCheckbox.Size = new Size(57, 19);
            rentCheckbox.TabIndex = 17;
            rentCheckbox.TabStop = true;
            rentCheckbox.Text = "Kiralık";
            rentCheckbox.UseVisualStyleBackColor = true;
            rentCheckbox.CheckedChanged += rentCheckbox_CheckedChanged;
            // 
            // rentPriceLabel
            // 
            rentPriceLabel.AutoSize = true;
            rentPriceLabel.Location = new Point(11, 29);
            rentPriceLabel.Name = "rentPriceLabel";
            rentPriceLabel.Size = new Size(73, 15);
            rentPriceLabel.TabIndex = 18;
            rentPriceLabel.Text = "Kiralık Ücreti";
            // 
            // depositLabel
            // 
            depositLabel.AutoSize = true;
            depositLabel.Location = new Point(11, 63);
            depositLabel.Name = "depositLabel";
            depositLabel.Size = new Size(54, 15);
            depositLabel.TabIndex = 19;
            depositLabel.Text = "Depozito";
            // 
            // rentPrice
            // 
            rentPrice.Location = new Point(90, 21);
            rentPrice.Name = "rentPrice";
            rentPrice.Size = new Size(100, 23);
            rentPrice.TabIndex = 20;
            // 
            // depositPrice
            // 
            depositPrice.Location = new Point(90, 60);
            depositPrice.Name = "depositPrice";
            depositPrice.Size = new Size(100, 23);
            depositPrice.TabIndex = 21;
            // 
            // salesPriceLabel
            // 
            salesPriceLabel.AutoSize = true;
            salesPriceLabel.Location = new Point(19, 28);
            salesPriceLabel.Name = "salesPriceLabel";
            salesPriceLabel.Size = new Size(65, 15);
            salesPriceLabel.TabIndex = 19;
            salesPriceLabel.Text = "Satış Ücreti";
            // 
            // salesPrice
            // 
            salesPrice.Location = new Point(90, 25);
            salesPrice.Name = "salesPrice";
            salesPrice.Size = new Size(100, 23);
            salesPrice.TabIndex = 21;
            // 
            // TitleLabel
            // 
            TitleLabel.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TitleLabel.Location = new Point(284, 23);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(120, 22);
            TitleLabel.TabIndex = 22;
            TitleLabel.Text = "İlan Oluşturma";
            // 
            // propertGroup
            // 
            propertGroup.Controls.Add(roomCountLabel);
            propertGroup.Controls.Add(roomCount);
            propertGroup.Controls.Add(floorNOLabel);
            propertGroup.Controls.Add(floorNOTextbox);
            propertGroup.Controls.Add(areaLabel);
            propertGroup.Controls.Add(areaTextbox);
            propertGroup.Controls.Add(districtLabel);
            propertGroup.Controls.Add(districtBox);
            propertGroup.Controls.Add(homeTypeLabel);
            propertGroup.Controls.Add(homeTypebox);
            propertGroup.Controls.Add(buildDateBox);
            propertGroup.Controls.Add(buildDateLabel);
            propertGroup.Location = new Point(12, 64);
            propertGroup.Name = "propertGroup";
            propertGroup.Size = new Size(329, 222);
            propertGroup.TabIndex = 23;
            propertGroup.TabStop = false;
            propertGroup.Text = "Genel Özellikler";
            // 
            // saleGroup
            // 
            saleGroup.Controls.Add(salesPrice);
            saleGroup.Controls.Add(salesPriceLabel);
            saleGroup.Location = new Point(420, 96);
            saleGroup.Name = "saleGroup";
            saleGroup.Size = new Size(282, 61);
            saleGroup.TabIndex = 24;
            saleGroup.TabStop = false;
            saleGroup.Text = "Satış Bilgileri";
            // 
            // rentGroup
            // 
            rentGroup.Controls.Add(rentPrice);
            rentGroup.Controls.Add(rentPriceLabel);
            rentGroup.Controls.Add(depositPrice);
            rentGroup.Controls.Add(depositLabel);
            rentGroup.Location = new Point(420, 180);
            rentGroup.Name = "rentGroup";
            rentGroup.Size = new Size(282, 106);
            rentGroup.TabIndex = 25;
            rentGroup.TabStop = false;
            rentGroup.Text = "Kiralık Bilgileri";
            // 
            // createBtn
            // 
            createBtn.Location = new Point(595, 303);
            createBtn.Name = "createBtn";
            createBtn.Size = new Size(107, 28);
            createBtn.TabIndex = 26;
            createBtn.Text = "İlan Oluştur";
            createBtn.UseVisualStyleBackColor = true;
            createBtn.Click += createBtn_Click;
            // 
            // rsltText
            // 
            rsltText.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rsltText.Location = new Point(284, 46);
            rsltText.Name = "rsltText";
            rsltText.Size = new Size(120, 23);
            rsltText.TabIndex = 27;
            rsltText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Create
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 341);
            Controls.Add(rsltText);
            Controls.Add(createBtn);
            Controls.Add(rentGroup);
            Controls.Add(saleGroup);
            Controls.Add(propertGroup);
            Controls.Add(TitleLabel);
            Controls.Add(rentCheckbox);
            Controls.Add(saleCheckbox);
            Controls.Add(homeStatusLabel);
            Name = "Create";
            Text = "Create";
            Load += Create_Load;
            ((System.ComponentModel.ISupportInitialize)roomCount).EndInit();
            propertGroup.ResumeLayout(false);
            propertGroup.PerformLayout();
            saleGroup.ResumeLayout(false);
            saleGroup.PerformLayout();
            rentGroup.ResumeLayout(false);
            rentGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label roomCountLabel;
        private NumericUpDown roomCount;
        private Label floorNOLabel;
        private TextBox floorNOTextbox;
        private Label areaLabel;
        private TextBox areaTextbox;
        private Label districtLabel;
        private ComboBox districtBox;
        private Label homeTypeLabel;
        private ComboBox homeTypebox;
        private Label buildDateLabel;
        private DateTimePicker buildDateBox;
        private Label homeStatusLabel;
        private RadioButton saleCheckbox;
        private RadioButton rentCheckbox;
        private Label rentPriceLabel;
        private Label depositLabel;
        private TextBox rentPrice;
        private TextBox depositPrice;
        private Label salesPriceLabel;
        private TextBox salesPrice;
        private Label TitleLabel;
        private GroupBox propertGroup;
        private GroupBox saleGroup;
        private GroupBox rentGroup;
        private Button createBtn;
        private Label rsltText;
    }
}