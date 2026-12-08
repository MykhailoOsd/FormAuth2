namespace FormAuth2
{
    public partial class HelloForm : Form
    {
        public HelloForm(string name)
        {
            InitializeComponent();
            lblHello.Text = "Вітаємо, " + name + "!";
            this.FormClosed += HelloForm_FormClosed;
        }

        private void HelloForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void lblHello_Click(object sender, EventArgs e)
        {
        }
    }
}