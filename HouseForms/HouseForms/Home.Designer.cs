namespace HouseForms
{
    partial class Home
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            createItemBtn = new Button();
            queryItemBtn = new Button();
            headerLabel = new Label();
            exitBtn = new Button();
            SuspendLayout();
            // 
            // createItemBtn
            // 
            createItemBtn.BackColor = Color.Green;
            createItemBtn.FlatStyle = FlatStyle.Flat;
            createItemBtn.ForeColor = Color.White;
            createItemBtn.Location = new Point(12, 73);
            createItemBtn.Name = "createItemBtn";
            createItemBtn.Size = new Size(212, 41);
            createItemBtn.TabIndex = 0;
            createItemBtn.Text = "Kayıt Oluştur";
            createItemBtn.UseVisualStyleBackColor = false;
            createItemBtn.Click += createItemBtn_Click;
            // 
            // queryItemBtn
            // 
            queryItemBtn.BackColor = Color.RoyalBlue;
            queryItemBtn.FlatStyle = FlatStyle.Flat;
            queryItemBtn.ForeColor = Color.White;
            queryItemBtn.Location = new Point(230, 73);
            queryItemBtn.Name = "queryItemBtn";
            queryItemBtn.Size = new Size(231, 40);
            queryItemBtn.TabIndex = 1;
            queryItemBtn.Text = "Kayıt Sorgula";
            queryItemBtn.UseVisualStyleBackColor = false;
            queryItemBtn.Click += queryItemBtn_Click;
            // 
            // headerLabel
            // 
            headerLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            headerLabel.Location = new Point(163, 9);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(145, 35);
            headerLabel.TabIndex = 2;
            headerLabel.Text = "Emlak Otomasyon";
            headerLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // exitBtn
            // 
            exitBtn.BackColor = SystemColors.Control;
            exitBtn.Location = new Point(395, 167);
            exitBtn.Name = "exitBtn";
            exitBtn.Size = new Size(75, 23);
            exitBtn.TabIndex = 3;
            exitBtn.Text = "Çıkış Yap";
            exitBtn.UseVisualStyleBackColor = false;
            exitBtn.Click += exitBtn_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(473, 193);
            Controls.Add(exitBtn);
            Controls.Add(headerLabel);
            Controls.Add(queryItemBtn);
            Controls.Add(createItemBtn);
            MaximizeBox = false;
            Name = "Home";
            Text = "Ana Sayfa";
            ResumeLayout(false);
        }

        #endregion

        private Button createItemBtn;
        private Button queryItemBtn;
        private Label headerLabel;
        private Button exitBtn;
    }
}
