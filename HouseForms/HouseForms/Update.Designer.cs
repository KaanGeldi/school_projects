namespace HouseForms
{
    partial class Update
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
            TitleLabel = new Label();
            rentGroup = new GroupBox();
            rentPrice = new TextBox();
            rentPriceLabel = new Label();
            depositPrice = new TextBox();
            depositLabel = new Label();
            saleGroup = new GroupBox();
            salesPrice = new TextBox();
            salesPriceLabel = new Label();
            propertGroup = new GroupBox();
            statucCheckbox = new CheckBox();
            statusLabel = new Label();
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
            buildDateBox = new DateTimePicker();
            buildDateLabel = new Label();
            rentCheckbox = new RadioButton();
            saleCheckbox = new RadioButton();
            homeStatusLabel = new Label();
            saveBtn = new Button();
            deleteBtn = new Button();
            rentGroup.SuspendLayout();
            saleGroup.SuspendLayout();
            propertGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)roomCount).BeginInit();
            SuspendLayout();
            // 
            // TitleLabel
            // 
            TitleLabel.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TitleLabel.Location = new Point(308, 27);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(123, 22);
            TitleLabel.TabIndex = 31;
            TitleLabel.Text = "İlan Düzenleme";
            // 
            // rentGroup
            // 
            rentGroup.Controls.Add(rentPrice);
            rentGroup.Controls.Add(rentPriceLabel);
            rentGroup.Controls.Add(depositPrice);
            rentGroup.Controls.Add(depositLabel);
            rentGroup.Location = new Point(420, 179);
            rentGroup.Name = "rentGroup";
            rentGroup.Size = new Size(282, 106);
            rentGroup.TabIndex = 37;
            rentGroup.TabStop = false;
            rentGroup.Text = "Kiralık Bilgileri";
            // 
            // rentPrice
            // 
            rentPrice.Location = new Point(90, 21);
            rentPrice.Name = "rentPrice";
            rentPrice.Size = new Size(100, 23);
            rentPrice.TabIndex = 20;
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
            // depositPrice
            // 
            depositPrice.Location = new Point(90, 60);
            depositPrice.Name = "depositPrice";
            depositPrice.Size = new Size(100, 23);
            depositPrice.TabIndex = 21;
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
            // saleGroup
            // 
            saleGroup.Controls.Add(salesPrice);
            saleGroup.Controls.Add(salesPriceLabel);
            saleGroup.Location = new Point(420, 95);
            saleGroup.Name = "saleGroup";
            saleGroup.Size = new Size(282, 61);
            saleGroup.TabIndex = 36;
            saleGroup.TabStop = false;
            saleGroup.Text = "Satış Bilgileri";
            // 
            // salesPrice
            // 
            salesPrice.Location = new Point(90, 25);
            salesPrice.Name = "salesPrice";
            salesPrice.Size = new Size(100, 23);
            salesPrice.TabIndex = 21;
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
            // propertGroup
            // 
            propertGroup.Controls.Add(statucCheckbox);
            propertGroup.Controls.Add(statusLabel);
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
            propertGroup.Location = new Point(12, 63);
            propertGroup.Name = "propertGroup";
            propertGroup.Size = new Size(329, 266);
            propertGroup.TabIndex = 35;
            propertGroup.TabStop = false;
            propertGroup.Text = "Genel Özellikler";
            // 
            // statucCheckbox
            // 
            statucCheckbox.AutoSize = true;
            statucCheckbox.Checked = true;
            statucCheckbox.CheckState = CheckState.Checked;
            statucCheckbox.Location = new Point(105, 226);
            statucCheckbox.Name = "statucCheckbox";
            statucCheckbox.Size = new Size(51, 19);
            statucCheckbox.TabIndex = 39;
            statucCheckbox.Text = "Aktif";
            statucCheckbox.UseVisualStyleBackColor = true;
            statucCheckbox.CheckedChanged += statucCheckbox_CheckedChanged;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(44, 226);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(54, 15);
            statusLabel.TabIndex = 15;
            statusLabel.Text = "Durumu:";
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
            // buildDateBox
            // 
            buildDateBox.Location = new Point(105, 186);
            buildDateBox.Name = "buildDateBox";
            buildDateBox.Size = new Size(218, 23);
            buildDateBox.TabIndex = 14;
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
            // rentCheckbox
            // 
            rentCheckbox.AutoSize = true;
            rentCheckbox.Location = new Point(572, 61);
            rentCheckbox.Name = "rentCheckbox";
            rentCheckbox.Size = new Size(57, 19);
            rentCheckbox.TabIndex = 34;
            rentCheckbox.TabStop = true;
            rentCheckbox.Text = "Kiralık";
            rentCheckbox.UseVisualStyleBackColor = true;
            rentCheckbox.CheckedChanged += rentCheckbox_CheckedChanged;
            // 
            // saleCheckbox
            // 
            saleCheckbox.AutoSize = true;
            saleCheckbox.Location = new Point(510, 61);
            saleCheckbox.Name = "saleCheckbox";
            saleCheckbox.Size = new Size(56, 19);
            saleCheckbox.TabIndex = 33;
            saleCheckbox.TabStop = true;
            saleCheckbox.Text = "Satılık";
            saleCheckbox.UseVisualStyleBackColor = true;
            saleCheckbox.CheckedChanged += saleCheckbox_CheckedChanged;
            // 
            // homeStatusLabel
            // 
            homeStatusLabel.AutoSize = true;
            homeStatusLabel.Location = new Point(439, 63);
            homeStatusLabel.Name = "homeStatusLabel";
            homeStatusLabel.Size = new Size(56, 15);
            homeStatusLabel.TabIndex = 32;
            homeStatusLabel.Text = "İlan Türü:";
            // 
            // saveBtn
            // 
            saveBtn.Location = new Point(613, 300);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(89, 29);
            saveBtn.TabIndex = 38;
            saveBtn.Text = "Kaydet";
            saveBtn.UseVisualStyleBackColor = true;
            saveBtn.Click += saveBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.Location = new Point(510, 300);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(89, 29);
            deleteBtn.TabIndex = 39;
            deleteBtn.Text = "Sil";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // Update
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 341);
            Controls.Add(deleteBtn);
            Controls.Add(saveBtn);
            Controls.Add(rentGroup);
            Controls.Add(saleGroup);
            Controls.Add(propertGroup);
            Controls.Add(rentCheckbox);
            Controls.Add(saleCheckbox);
            Controls.Add(homeStatusLabel);
            Controls.Add(TitleLabel);
            MaximizeBox = false;
            Name = "Update";
            Text = "Update";
            Load += Update_Load;
            rentGroup.ResumeLayout(false);
            rentGroup.PerformLayout();
            saleGroup.ResumeLayout(false);
            saleGroup.PerformLayout();
            propertGroup.ResumeLayout(false);
            propertGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)roomCount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label TitleLabel;
        private GroupBox rentGroup;
        private TextBox rentPrice;
        private Label rentPriceLabel;
        private TextBox depositPrice;
        private Label depositLabel;
        private GroupBox saleGroup;
        private TextBox salesPrice;
        private Label salesPriceLabel;
        private GroupBox propertGroup;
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
        private DateTimePicker buildDateBox;
        private Label buildDateLabel;
        private RadioButton rentCheckbox;
        private RadioButton saleCheckbox;
        private Label homeStatusLabel;
        private Button saveBtn;
        private CheckBox statucCheckbox;
        private Label statusLabel;
        private Button deleteBtn;
    }
}