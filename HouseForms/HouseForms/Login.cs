using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using HouseClasses;

namespace HouseForms
{

    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }


        private void Login_Load(object sender, EventArgs e)
        {
        }


        private bool checkUser(string username, string password)
        {
            bool isCheck = false;

            string projectDirectory = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            string line;

            StreamReader sr = new StreamReader(projectDirectory + "\\users.txt");
            line = sr.ReadLine();
            while (line != null)
            {
                string[] user = line.Split(",");
                if (user.Length > 0)
                {
                    if (user[0] == username && user[1] == password)
                    {
                        isCheck = true;
                        break;
                    }
                }
                line = sr.ReadLine();
            }
            sr.Close();

            return isCheck;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = usernameTextbox.Text.ToString();
            string password = passwordTextbox.Text.ToString();

            bool isLogin = checkUser(username, password);
            if (isLogin)
            {
                Home homepage = new Home();
                homepage.Show();
                this.Hide();
            }else
            {
                errorLabel.Text = "Kullanıcı Adınız veya Şifreniz Yanlış";
            }

        }
    }
}
