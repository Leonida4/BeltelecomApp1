using System;
using Microsoft.Data.SqlClient;

using System.Windows.Forms;

namespace BeltelecomApp
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            UiStyle.StyleForm(this);
            UiStyle.StyleButton(btnRegister);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var pass = txtPassword.Text;
            var pass2 = txtPasswordConfirm.Text;
            var fullName = txtFullName.Text.Trim();
            var email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            if (pass != pass2)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            using (var con = DB.Get())
            {
                con.Open();

                // Проверка логина
                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Login=@l", con);
                checkCmd.Parameters.AddWithValue("@l", login);
                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Логин уже занят");
                    return;
                }

                // Создание пользователя
                var cmdUser = new SqlCommand(
                    "INSERT INTO Users (Login, Password, Role) OUTPUT INSERTED.Id VALUES (@l,@p,'Client')",
                    con);
                cmdUser.Parameters.AddWithValue("@l", login);
                cmdUser.Parameters.AddWithValue("@p", pass);
                int userId = (int)cmdUser.ExecuteScalar();

                // Создание клиента
                var cmdClient = new SqlCommand(
                    "INSERT INTO Clients (UserId, FullName, Email, Balance) VALUES (@u,@f,@e,0)",
                    con);
                cmdClient.Parameters.AddWithValue("@u", userId);
                cmdClient.Parameters.AddWithValue("@f", fullName);
                cmdClient.Parameters.AddWithValue("@e", (object)email ?? DBNull.Value);
                cmdClient.ExecuteNonQuery();

                MessageBox.Show("Регистрация успешна");
                this.Close();
            }
        }
    }
}
