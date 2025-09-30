namespace Cafeteria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "0000")
            {
                this.Hide();
                ManagerUI manager = new ManagerUI();
                manager.ShowDialog();
                this.Close();
            }
            else if (txtUsername.Text == "user" && txtPassword.Text == "1234")
            {
                this.Hide();
                Cashier cashier = new Cashier();
                cashier.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
