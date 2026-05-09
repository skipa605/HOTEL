using System;
using System.Windows.Forms;
using Npgsql;

namespace ConsoleApp3
{
    public partial class LoginForm : Form
    {
        public int LoggedUserId { get; private set; }
        public string LoggedUserRole { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
            // Принудительно подписываем обработчик, если в дизайнере нет
            this.btnLogin.Click += btnLogin_Click;
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnLogin, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnRegister, isPrimary: false);
            ThemeHelper.StyleGunaLabel(label1);
            ThemeHelper.StyleGunaLabel(label2);
            ThemeHelper.StyleGunaLabel(Label3);
            ThemeHelper.StyleGunaTextBox(txtLogin, "Введите логин");
            ThemeHelper.StyleGunaTextBox(txtPassword, "Введите пароль");
            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, role, password FROM users WHERE login = @login";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string role = reader.GetString(1);
                            string storedPassword = reader.GetString(2);
                            bool success = false;

                            if (PasswordHelper.IsMd5Hash(storedPassword))
                            {
                                success = storedPassword == PasswordHelper.HashPassword(password);
                            }
                            else
                            {
                                success = storedPassword == password;
                                if (success)
                                {
                                    string updateHash = "UPDATE users SET password = @hash WHERE id = @id";
                                    using (var cmd2 = new NpgsqlCommand(updateHash, conn))
                                    {
                                        cmd2.Parameters.AddWithValue("@hash", PasswordHelper.HashPassword(password));
                                        cmd2.Parameters.AddWithValue("@id", id);
                                        cmd2.ExecuteNonQuery();
                                    }
                                }
                            }

                            if (success)
                            {
                                LoggedUserId = id;
                                LoggedUserRole = role;
                                DialogResult = DialogResult.OK;
                                Close();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            using (var regForm = new RegisterForm())
            {
                regForm.ShowDialog();
            }
        }
    }
}