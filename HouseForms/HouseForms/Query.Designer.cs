namespace HouseForms
{
    partial class Query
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
            itemList = new ListBox();
            groupBox1 = new GroupBox();
            statusCheckbox = new CheckBox();
            rentCheckbox = new CheckBox();
            salesCheckbox = new CheckBox();
            statusTypeLabel = new Label();
            statusLabel = new Label();
            homeTypeLabel = new Label();
            homeTypeBox = new ComboBox();
            areaLabel = new Label();
            maxArea = new TextBox();
            maxPrice = new TextBox();
            minArea = new TextBox();
            minPrice = new TextBox();
            PriceLabel = new Label();
            maxRoomCount = new NumericUpDown();
            minRoomCount = new NumericUpDown();
            roomCountLabel = new Label();
            districtBox = new ComboBox();
            districtLabel = new Label();
            label1 = new Label();
            la = new GroupBox();
            AreaSort = new RadioButton();
            roomCountSort = new RadioButton();
            priceSort = new RadioButton();
            queryBtn = new Button();
            clearBtn = new Button();
            editBtn = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)maxRoomCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minRoomCount).BeginInit();
            la.SuspendLayout();
            SuspendLayout();
            // 
            // itemList
            // 
            itemList.FormattingEnabled = true;
            itemList.ItemHeight = 15;
            itemList.Location = new Point(12, 149);
            itemList.Name = "itemList";
            itemList.Size = new Size(776, 229);
            itemList.TabIndex = 0;
            itemList.SelectedIndexChanged += itemList_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(statusCheckbox);
            groupBox1.Controls.Add(rentCheckbox);
            groupBox1.Controls.Add(salesCheckbox);
            groupBox1.Controls.Add(statusTypeLabel);
            groupBox1.Controls.Add(statusLabel);
            groupBox1.Controls.Add(homeTypeLabel);
            groupBox1.Controls.Add(homeTypeBox);
            groupBox1.Controls.Add(areaLabel);
            groupBox1.Controls.Add(maxArea);
            groupBox1.Controls.Add(maxPrice);
            groupBox1.Controls.Add(minArea);
            groupBox1.Controls.Add(minPrice);
            groupBox1.Controls.Add(PriceLabel);
            groupBox1.Controls.Add(maxRoomCount);
            groupBox1.Controls.Add(minRoomCount);
            groupBox1.Controls.Add(roomCountLabel);
            groupBox1.Controls.Add(districtBox);
            groupBox1.Controls.Add(districtLabel);
            groupBox1.Location = new Point(12, 43);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(583, 100);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Seçenekler";
            // 
            // statusCheckbox
            // 
            statusCheckbox.AutoSize = true;
            statusCheckbox.Checked = true;
            statusCheckbox.CheckState = CheckState.Checked;
            statusCheckbox.Location = new Point(448, 49);
            statusCheckbox.Name = "statusCheckbox";
            statusCheckbox.Size = new Size(92, 19);
            statusCheckbox.TabIndex = 13;
            statusCheckbox.Text = "Aktif Olanlar";
            statusCheckbox.TextAlign = ContentAlignment.TopCenter;
            statusCheckbox.UseVisualStyleBackColor = true;
            statusCheckbox.CheckedChanged += statusCheckbox_CheckedChanged;
            // 
            // rentCheckbox
            // 
            rentCheckbox.Checked = true;
            rentCheckbox.CheckState = CheckState.Checked;
            rentCheckbox.Location = new Point(510, 74);
            rentCheckbox.Name = "rentCheckbox";
            rentCheckbox.Size = new Size(59, 24);
            rentCheckbox.TabIndex = 12;
            rentCheckbox.Text = "Kiralık";
            rentCheckbox.UseVisualStyleBackColor = true;
            rentCheckbox.CheckedChanged += rentCheckbox_CheckedChanged;
            // 
            // salesCheckbox
            // 
            salesCheckbox.Checked = true;
            salesCheckbox.CheckState = CheckState.Checked;
            salesCheckbox.Location = new Point(448, 74);
            salesCheckbox.Name = "salesCheckbox";
            salesCheckbox.Size = new Size(74, 24);
            salesCheckbox.TabIndex = 12;
            salesCheckbox.Text = "Satılık";
            salesCheckbox.UseVisualStyleBackColor = true;
            salesCheckbox.CheckedChanged += salesCheckbox_CheckedChanged;
            // 
            // statusTypeLabel
            // 
            statusTypeLabel.AutoSize = true;
            statusTypeLabel.Location = new Point(389, 74);
            statusTypeLabel.Name = "statusTypeLabel";
            statusTypeLabel.Size = new Size(53, 15);
            statusTypeLabel.TabIndex = 11;
            statusTypeLabel.Text = "İlan Türü";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(391, 49);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(51, 15);
            statusLabel.TabIndex = 11;
            statusLabel.Text = "Durumu";
            // 
            // homeTypeLabel
            // 
            homeTypeLabel.AutoSize = true;
            homeTypeLabel.Location = new Point(396, 22);
            homeTypeLabel.Name = "homeTypeLabel";
            homeTypeLabel.Size = new Size(46, 15);
            homeTypeLabel.TabIndex = 8;
            homeTypeLabel.Text = "Ev Türü";
            // 
            // homeTypeBox
            // 
            homeTypeBox.FormattingEnabled = true;
            homeTypeBox.Location = new Point(448, 19);
            homeTypeBox.Name = "homeTypeBox";
            homeTypeBox.Size = new Size(121, 23);
            homeTypeBox.TabIndex = 7;
            // 
            // areaLabel
            // 
            areaLabel.AutoSize = true;
            areaLabel.Location = new Point(201, 60);
            areaLabel.Name = "areaLabel";
            areaLabel.Size = new Size(31, 15);
            areaLabel.TabIndex = 6;
            areaLabel.Text = "Alan";
            // 
            // maxArea
            // 
            maxArea.Location = new Point(311, 57);
            maxArea.Name = "maxArea";
            maxArea.Size = new Size(60, 23);
            maxArea.TabIndex = 5;
            // 
            // maxPrice
            // 
            maxPrice.Location = new Point(311, 16);
            maxPrice.Name = "maxPrice";
            maxPrice.Size = new Size(60, 23);
            maxPrice.TabIndex = 5;
            // 
            // minArea
            // 
            minArea.Location = new Point(245, 57);
            minArea.Name = "minArea";
            minArea.Size = new Size(60, 23);
            minArea.TabIndex = 5;
            // 
            // minPrice
            // 
            minPrice.Location = new Point(245, 16);
            minPrice.Name = "minPrice";
            minPrice.Size = new Size(60, 23);
            minPrice.TabIndex = 5;
            // 
            // PriceLabel
            // 
            PriceLabel.AutoSize = true;
            PriceLabel.Location = new Point(201, 19);
            PriceLabel.Name = "PriceLabel";
            PriceLabel.Size = new Size(32, 15);
            PriceLabel.TabIndex = 4;
            PriceLabel.Text = "Fiyat";
            // 
            // maxRoomCount
            // 
            maxRoomCount.Location = new Point(134, 56);
            maxRoomCount.Name = "maxRoomCount";
            maxRoomCount.Size = new Size(55, 23);
            maxRoomCount.TabIndex = 3;
            // 
            // minRoomCount
            // 
            minRoomCount.Location = new Point(73, 56);
            minRoomCount.Name = "minRoomCount";
            minRoomCount.Size = new Size(55, 23);
            minRoomCount.TabIndex = 3;
            // 
            // roomCountLabel
            // 
            roomCountLabel.AutoSize = true;
            roomCountLabel.Location = new Point(6, 58);
            roomCountLabel.Name = "roomCountLabel";
            roomCountLabel.Size = new Size(61, 15);
            roomCountLabel.TabIndex = 2;
            roomCountLabel.Text = "Oda Sayısı";
            // 
            // districtBox
            // 
            districtBox.AutoCompleteMode = AutoCompleteMode.Append;
            districtBox.FormattingEnabled = true;
            districtBox.Location = new Point(73, 16);
            districtBox.Name = "districtBox";
            districtBox.Size = new Size(121, 23);
            districtBox.TabIndex = 1;
            // 
            // districtLabel
            // 
            districtLabel.AutoSize = true;
            districtLabel.Location = new Point(33, 19);
            districtLabel.Name = "districtLabel";
            districtLabel.Size = new Size(34, 15);
            districtLabel.TabIndex = 0;
            districtLabel.Text = "Semt";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(333, 19);
            label1.Name = "label1";
            label1.Size = new Size(121, 21);
            label1.TabIndex = 2;
            label1.Text = "İlan Sorgulama";
            // 
            // la
            // 
            la.Controls.Add(AreaSort);
            la.Controls.Add(roomCountSort);
            la.Controls.Add(priceSort);
            la.Location = new Point(613, 43);
            la.Name = "la";
            la.Size = new Size(175, 100);
            la.TabIndex = 3;
            la.TabStop = false;
            la.Text = "Sıralama";
            // 
            // AreaSort
            // 
            AreaSort.AutoSize = true;
            AreaSort.Location = new Point(7, 70);
            AreaSort.Name = "AreaSort";
            AreaSort.Size = new Size(49, 19);
            AreaSort.TabIndex = 2;
            AreaSort.TabStop = true;
            AreaSort.Text = "Alan";
            AreaSort.UseVisualStyleBackColor = true;
            // 
            // roomCountSort
            // 
            roomCountSort.AutoSize = true;
            roomCountSort.Location = new Point(7, 45);
            roomCountSort.Name = "roomCountSort";
            roomCountSort.Size = new Size(79, 19);
            roomCountSort.TabIndex = 1;
            roomCountSort.TabStop = true;
            roomCountSort.Text = "Oda Sayısı";
            roomCountSort.UseVisualStyleBackColor = true;
            // 
            // priceSort
            // 
            priceSort.AutoSize = true;
            priceSort.Location = new Point(7, 20);
            priceSort.Name = "priceSort";
            priceSort.Size = new Size(50, 19);
            priceSort.TabIndex = 0;
            priceSort.TabStop = true;
            priceSort.Text = "Fiyat";
            priceSort.UseVisualStyleBackColor = true;
            // 
            // queryBtn
            // 
            queryBtn.Location = new Point(12, 400);
            queryBtn.Name = "queryBtn";
            queryBtn.Size = new Size(75, 23);
            queryBtn.TabIndex = 4;
            queryBtn.Text = "Sorgula";
            queryBtn.UseVisualStyleBackColor = true;
            queryBtn.Click += queryBtn_Click;
            // 
            // clearBtn
            // 
            clearBtn.Location = new Point(93, 400);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(75, 23);
            clearBtn.TabIndex = 5;
            clearBtn.Text = "Temizle";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // editBtn
            // 
            editBtn.BackgroundImageLayout = ImageLayout.Center;
            editBtn.Enabled = false;
            editBtn.Location = new Point(620, 400);
            editBtn.Name = "editBtn";
            editBtn.Size = new Size(168, 23);
            editBtn.TabIndex = 6;
            editBtn.Text = "Ayrıntı / Düzenle";
            editBtn.UseVisualStyleBackColor = true;
            editBtn.Click += editBtn_Click;
            // 
            // Query
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 435);
            Controls.Add(editBtn);
            Controls.Add(clearBtn);
            Controls.Add(queryBtn);
            Controls.Add(la);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Controls.Add(itemList);
            MaximizeBox = false;
            Name = "Query";
            Text = "Query";
            Load += Query_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)maxRoomCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)minRoomCount).EndInit();
            la.ResumeLayout(false);
            la.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox itemList;
        private GroupBox groupBox1;
        private Label label1;
        private NumericUpDown maxRoomCount;
        private NumericUpDown minRoomCount;
        private Label roomCountLabel;
        private ComboBox districtBox;
        private Label districtLabel;
        private Label areaLabel;
        private TextBox maxArea;
        private TextBox maxPrice;
        private TextBox minArea;
        private TextBox minPrice;
        private Label PriceLabel;
        private Label homeTypeLabel;
        private ComboBox homeTypeBox;
        private Label statusLabel;
        private GroupBox la;
        private RadioButton AreaSort;
        private RadioButton roomCountSort;
        private RadioButton priceSort;
        private Label statusTypeLabel;
        private CheckBox rentCheckbox;
        private CheckBox salesCheckbox;
        private CheckBox statusCheckbox;
        private Button queryBtn;
        private Button clearBtn;
        private Button editBtn;
    }
}