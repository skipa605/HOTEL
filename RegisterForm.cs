using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace ConsoleApp3
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaLabel(lblFirstName, "Имя:");
            ThemeHelper.StyleGunaLabel(lblLastName, "Фамилия:");
            ThemeHelper.StyleGunaLabel(lblPhone, "Телефон:");
            ThemeHelper.StyleGunaLabel(lblEmail, "Email:");
            ThemeHelper.StyleGunaLabel(lblLogin, "Логин:");
            ThemeHelper.StyleGunaLabel(lblPassword, "Пароль:");
            ThemeHelper.StyleGunaLabel(lblConfirm, "Подтверждение:");

            ThemeHelper.StyleGunaTextBox(txtFirstName, "Имя");
            ThemeHelper.StyleGunaTextBox(txtLastName, "Фамилия");
            ThemeHelper.StyleGunaTextBox(txtPhone, "Телефон");
            ThemeHelper.StyleGunaTextBox(txtEmail, "Email");
            ThemeHelper.StyleGunaTextBox(txtLogin, "Логин");
            ThemeHelper.StyleGunaTextBox(txtPassword, "Пароль");
            txtPassword.PasswordChar = '*';
            ThemeHelper.StyleGunaTextBox(txtConfirmPassword, "Повторите пароль");
            txtConfirmPassword.PasswordChar = '*';

            ThemeHelper.StyleGunaButton(btnRegister, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnCancel, isPrimary: false);

            btnRegister.Text = "Зарегистрироваться";
            btnCancel.Text = "Отмена";

            btnRegister.Click += btnRegister_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private bool IsLoginAvailable(string login)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM users WHERE login = @login";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    long count = (long)cmd.ExecuteScalar();
                    return count == 0;
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
            {
                MessageBox.Show("Введите имя и фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не менее 6 символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsLoginAvailable(login))
            {
                MessageBox.Show("Логин уже занят", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Хешируем пароль перед сохранением
                string hashedPassword = PasswordHelper.HashPassword(password);

                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO users (first_name, last_name, phone, email, login, password, role)
                                   VALUES (@fn, @ln, @ph, @em, @log, @pass, 'клиент')";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", firstName);
                        cmd.Parameters.AddWithValue("@ln", lastName);
                        cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                        cmd.Parameters.AddWithValue("@em", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                        cmd.Parameters.AddWithValue("@log", login);
                        cmd.Parameters.AddWithValue("@pass", hashedPassword); // ← изменено: передаём хеш
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
        }
    }
}