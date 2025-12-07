namespace HouseForms
{
    partial class Login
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
            loginBtn = new Button();
            usernameLabel = new Label();
            passwordLabel = new Label();
            label3 = new Label();
            passwordTextbox = new TextBox();
            usernameTextbox = new TextBox();
            errorLabel = new Label();
            SuspendLayout();
            // 
            // loginBtn
            // 
            loginBtn.Location = new Point(37, 208);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(225, 23);
            loginBtn.TabIndex = 0;
            loginBtn.Text = "Giriş Yap";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // usernameLabel
            // 
            usernameLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameLabel.Location = new Point(30, 110);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(100, 23);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Kullanıcı Adı";
            // 
            // passwordLabel
            // 
            passwordLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordLabel.Location = new Point(30, 153);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(100, 23);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "Şifre";
            // 
            // label3
            // 
            label3.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 43);
            label3.Name = "label3";
            label3.Size = new Size(218, 23);
            label3.TabIndex = 3;
            label3.Text = "Emlak Otomasyon";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // passwordTextbox
            // 
            passwordTextbox.Location = new Point(37, 169);
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.Size = new Size(225, 23);
            passwordTextbox.TabIndex = 4;
            passwordTextbox.UseSystemPasswordChar = true;
            // 
            // usernameTextbox
            // 
            usernameTextbox.Location = new Point(37, 127);
            usernameTextbox.Name = "usernameTextbox";
            usernameTextbox.Size = new Size(225, 23);
            usernameTextbox.TabIndex = 5;
            // 
            // errorLabel
            // 
            errorLabel.ForeColor = Color.Red;
            errorLabel.Location = new Point(37, 84);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(225, 23);
            errorLabel.TabIndex = 6;
            errorLabel.Text = "\r\n";
            errorLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(296, 262);
            Controls.Add(errorLabel);
            Controls.Add(usernameTextbox);
            Controls.Add(passwordTextbox);
            Controls.Add(label3);
            Controls.Add(passwordLabel);
            Controls.Add(usernameLabel);
            Controls.Add(loginBtn);
            MaximizeBox = false;
            Name = "Login";
            ShowIcon = false;
            Text = "Login";
            Load += Login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginBtn;
        private Label usernameLabel;
        private Label passwordLabel;
        private Label label3;
        private TextBox passwordTextbox;
        private TextBox usernameTextbox;
        private Label errorLabel;
    }
}