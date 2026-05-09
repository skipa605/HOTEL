using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ConsoleApp3
{
    public partial class UserEditForm : Form
    {
        private DataRowView userData;

        public UserEditForm(DataRowView row = null)
        {
            InitializeComponent();
            userData = row;
            ApplyTheme();
            if (userData != null)
                LoadUserData();
            else
                Text = "Добавление пользователя";
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnSave, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnCancel, isPrimary: false);
            ThemeHelper.StyleGunaTextBox(txtFirstName, "Имя");
            ThemeHelper.StyleGunaTextBox(txtLastName, "Фамилия");
            ThemeHelper.StyleGunaTextBox(txtPhone, "Телефон");
            ThemeHelper.StyleGunaTextBox(txtEmail, "Email");
            ThemeHelper.StyleGunaTextBox(txtLogin, "Логин");
            ThemeHelper.StyleGunaTextBox(txtPassword, userData == null ? "Пароль" : "Новый пароль (оставьте пустым)");
            txtPassword.PasswordChar = '*';
            ThemeHelper.StyleGunaComboBox(cmbRole);
            ThemeHelper.StyleGunaTextBox(txtPassport, "Номер паспорта");
            ThemeHelper.StyleGunaTextBox(txtNotes, "Примечания", multiline: true);
            ThemeHelper.StyleGunaCheckBox(chkManageRooms);

            lblFirstName.Text = "Имя:";
            lblLastName.Text = "Фамилия:";
            lblPhone.Text = "Телефон:";
            lblEmail.Text = "Email:";
            lblLogin.Text = "Логин:";
            lblPassword.Text = userData == null ? "Пароль:" : "Новый пароль (оставьте пустым):";
            lblRole.Text = "Роль:";
            lblPassport.Text = "Паспорт:";
            lblNotes.Text = "Примечания:";
            chkManageRooms.Text = "Может управлять номерами";

            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "клиент", "админ", "бухгалтер", "сервисный_персонал" });
            cmbRole.SelectedIndex = 0;
        }

        private void LoadUserData()
        {
            Text = "Редактирование пользователя";
            txtFirstName.Text = userData["first_name"].ToString();
            txtLastName.Text = userData["last_name"].ToString();
            txtPhone.Text = userData["phone"]?.ToString() ?? "";
            txtEmail.Text = userData["email"]?.ToString() ?? "";
            txtLogin.Text = userData["login"].ToString();
            txtPassport.Text = userData["passport_number"]?.ToString() ?? "";
            txtNotes.Text = userData["client_notes"]?.ToString() ?? "";
            string role = userData["role"].ToString();
            if (cmbRole.Items.Contains(role)) cmbRole.SelectedItem = role;
            chkManageRooms.Checked = userData["can_manage_rooms"] != DBNull.Value && Convert.ToBoolean(userData["can_manage_rooms"]);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateData()) return;
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    if (userData == null) // добавление
                    {
                        // Хешируем пароль
                        string hashedPassword = PasswordHelper.HashPassword(txtPassword.Text.Trim());

                        string sql = @"INSERT INTO users (first_name, last_name, phone, email, login, password, role, passport_number, client_notes, can_manage_rooms)
                                       VALUES (@fn, @ln, @ph, @em, @log, @pwd, @role, @pass, @notes, @manage)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                            cmd.Parameters.AddWithValue("@em", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@log", txtLogin.Text.Trim());
                            cmd.Parameters.AddWithValue("@pwd", hashedPassword);   // хеш
                            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@pass", string.IsNullOrEmpty(txtPassport.Text) ? (object)DBNull.Value : txtPassport.Text.Trim());
                            cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
                            cmd.Parameters.AddWithValue("@manage", chkManageRooms.Checked);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else // редактирование
                    {
                        string sql = @"UPDATE users 
                                       SET first_name = @fn, last_name = @ln, phone = @ph, email = @em, login = @log,
                                           role = @role, passport_number = @pass, client_notes = @notes, can_manage_rooms = @manage";
                        // Если пароль изменён (не пуст и не плейсхолдер), хешируем и добавляем в запрос
                        if (!string.IsNullOrEmpty(txtPassword.Text) && txtPassword.Text != txtPassword.PlaceholderText)
                        {
                            string hashedPassword = PasswordHelper.HashPassword(txtPassword.Text.Trim());
                            sql += ", password = @pwd";
                            using (var cmd = new NpgsqlCommand(sql, conn))
                            {
                                SetCommonParameters(cmd);
                                cmd.Parameters.AddWithValue("@pwd", hashedPassword);
                                cmd.Parameters.AddWithValue("@id", userData["id"]);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (var cmd = new NpgsqlCommand(sql, conn))
                            {
                                SetCommonParameters(cmd);
                                cmd.Parameters.AddWithValue("@id", userData["id"]);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Вспомогательный метод для установки общих параметров (для редактирования)
        private void SetCommonParameters(NpgsqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
            cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
            cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@em", string.IsNullOrEmpty(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@log", txtLogin.Text.Trim());
            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@pass", string.IsNullOrEmpty(txtPassport.Text) ? (object)DBNull.Value : txtPassport.Text.Trim());
            cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
            cmd.Parameters.AddWithValue("@manage", chkManageRooms.Checked);
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return false;
            }
            if (userData == null && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }
            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void UserEditForm_Load(object sender, EventArgs e) { }
    }
}