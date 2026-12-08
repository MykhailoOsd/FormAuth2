using System.IO;

namespace FormAuth2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
            lblRegister.Click += lblRegister_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\data.txt";

            if (login == "" || password == "")
            {
                MessageBox.Show("Заповніть всі поля", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    if (File.Exists(path) == false)
                    {
                        File.Create(path).Close();
                    }

                    bool found = false;

                    using (StreamReader sr = new StreamReader(path))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            string[] parts = line.Split('|');
                            if (parts.Length == 2 && parts[0] == login && parts[1] == password)
                            {
                                found = true;
                            }
                        }
                    }

                    if (found == true)
                    {
                        HelloForm hello = new HelloForm(login);
                        hello.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неправильний логін або пароль", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не вдалося прочитати файл: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            this.Hide();
            reg.ShowDialog();
            this.Show();
        }
    }
}