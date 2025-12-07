namespace HouseForms
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login lgn = new Login();
            lgn.Show();
        }

        private void createItemBtn_Click(object sender, EventArgs e)
        {
            Create crt = new Create();
            crt.Show();
        }

        private void queryItemBtn_Click(object sender, EventArgs e)
        {
            Query qry = new Query();
            qry.Show();
        }

        private void updateItemBtn_Click(object sender, EventArgs e)
        {
            Update updt = new Update();
            updt.Show();
        }
    }
}
