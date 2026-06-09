using System;
using System.IO;
using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            UiStyle.StyleForm(this);
            InitUi();
        }

        private void InitUi()
        {
            // Заголовок
            lblTitle.Text = "Система учёта услуг Белтелеком";
            lblTitle.ForeColor = Color.White;



            // Кнопки
            UiStyle.StyleButton(btnLogin);
            UiStyle.StyleButton(btnRegister);

            // Роли
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Клиент");
            cmbRole.Items.Add("Оператор");
            cmbRole.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var pass = txtPassword.Text;
            var roleUi = cmbRole.SelectedItem.ToString();
            var role = roleUi == "Клиент" ? "Client" : "Operator";

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            using (var con = DB.Get())
            {
                con.Open();
                var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "SELECT Id, Login, Password, Role FROM Users WHERE Login=@l AND Role=@r",
                    con);
                cmd.Parameters.AddWithValue("@l", login);
                cmd.Parameters.AddWithValue("@r", role);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        MessageBox.Show("Пользователь не найден или роль не совпадает");
                        return;
                    }

                    var dbPass = r["Password"].ToString();
                    if (dbPass != pass)
                    {
                        MessageBox.Show("Неверный пароль");
                        return;
                    }

                    var user = new User
                    {
                        Id = (int)r["Id"],
                        Login = r["Login"].ToString(),
                        Password = dbPass,
                        Role = r["Role"].ToString()
                    };

                    if (user.Role == "Client")
                    {
                        var f = new ClientMainForm(user);
                        f.Show();
                    }
                    else
                    {
                        var f = new OperatorMainForm(user);
                        f.Show();
                    }

                    this.Hide();
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var f = new RegisterForm();
            f.ShowDialog();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click_1(object sender, EventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void picLogo_Click_1(object sender, EventArgs e)
        {

        }
    }
}
