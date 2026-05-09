using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ConsoleApp3
{
    public partial class ManageUsersForm : Form
    {
        private DataTable usersTable;

        public ManageUsersForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadUsersData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaDataGridView(dataGridViewUsers);
            ThemeHelper.StyleGunaButton(btnAdd, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnEdit, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnDelete, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnRefresh, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnClose, isPrimary: false);
            ThemeHelper.StyleGunaComboBox(cmbFilterRole);
            ThemeHelper.StyleGunaTextBox(txtSearch, "Поиск по имени, логину, email");

            lblTitle.Text = "Управление пользователями";
            btnAdd.Text = "Добавить";
            btnEdit.Text = "Редактировать";
            btnDelete.Text = "Удалить";
            btnRefresh.Text = "Обновить";
            btnClose.Text = "Закрыть";

            cmbFilterRole.Items.Clear();
            cmbFilterRole.Items.AddRange(new object[] { "Все", "клиент", "админ", "бухгалтер", "сервисный_персонал" });
            cmbFilterRole.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbFilterRole.SelectedIndexChanged += (s, e) => ApplyFilters();
        }

        private void LoadUsersData()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT id, first_name, last_name, phone, email, login, role,
                               passport_number, client_notes, work_schedule, can_manage_rooms
                        FROM users
                        ORDER BY last_name, first_name";
                    var da = new NpgsqlDataAdapter(query, conn);
                    usersTable = new DataTable();
                    da.Fill(usersTable);
                    dataGridViewUsers.DataSource = usersTable;
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilters()
        {
            if (usersTable == null) return;
            DataView dv = new DataView(usersTable);
            string filter = "";
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                filter = $"(first_name LIKE '%{search}%' OR last_name LIKE '%{search}%' OR login LIKE '%{search}%' OR email LIKE '%{search}%')";
            if (cmbFilterRole.SelectedIndex > 0)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"role = '{cmbFilterRole.SelectedItem}'";
            }
            dv.RowFilter = filter;
            dataGridViewUsers.DataSource = dv;
            lblTitle.Text = $"Управление пользователями ({dv.Count} из {usersTable.Rows.Count})";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new UserEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadUsersData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataRowView row = (DataRowView)dataGridViewUsers.CurrentRow.DataBoundItem;
            using (var editForm = new UserEditForm(row))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadUsersData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataRowView row = (DataRowView)dataGridViewUsers.CurrentRow.DataBoundItem;
            string userName = $"{row["last_name"]} {row["first_name"]}";
            if (MessageBox.Show($"Удалить пользователя {userName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();
                        using (var cmd = new NpgsqlCommand("DELETE FROM users WHERE id = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", row["id"]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadUsersData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadUsersData();
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}