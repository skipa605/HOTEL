using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ConsoleApp3
{
    public partial class ManageRoomsForm : Form
    {
        private DataTable roomsTable;
        private DataTable roomTypesTable;
        private DataTable buildingsTable;

        // Конструктор без параметров
        public ManageRoomsForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaDataGridView(dataGridViewRooms);
            ThemeHelper.StyleGunaButton(btnAdd, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnEdit, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnDelete, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnRefresh, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnClose, isPrimary: false);
            ThemeHelper.StyleGunaTextBox(txtSearch, "Номер комнаты");
            ThemeHelper.StyleGunaComboBox(cmbFilterBuilding);
            ThemeHelper.StyleGunaComboBox(cmbFilterType);
            ThemeHelper.StyleGunaComboBox(cmbFilterStatus);
            ThemeHelper.StyleGunaLabel(lblTitle, isTitle: true);

            lblTitle.Text = "Управление номерами";
            btnAdd.Text = "Добавить";
            btnEdit.Text = "Редактировать";
            btnDelete.Text = "Удалить";
            btnRefresh.Text = "Обновить";
            btnClose.Text = "Закрыть";
            txtSearch.PlaceholderText = "Поиск по номеру";
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbFilterStatus.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbFilterBuilding.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbFilterType.SelectedIndexChanged += (s, e) => ApplyFilters();

            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.AddRange(new object[] { "Все", "Свободен", "Занят" });
            cmbFilterStatus.SelectedIndex = 0;
        }

        private void LoadData()
        {
            try
            {
                LoadBuildings();
                LoadRoomTypes();
                LoadRoomsData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBuildings()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, name FROM buildings ORDER BY name";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    var adapter = new NpgsqlDataAdapter(cmd);
                    buildingsTable = new DataTable();
                    adapter.Fill(buildingsTable);
                }
            }
            cmbFilterBuilding.Items.Clear();
            cmbFilterBuilding.Items.Add("Все корпуса");
            foreach (DataRow row in buildingsTable.Rows)
                cmbFilterBuilding.Items.Add(row["name"].ToString());
            if (cmbFilterBuilding.Items.Count > 0) cmbFilterBuilding.SelectedIndex = 0;
        }

        private void LoadRoomTypes()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, name FROM room_types ORDER BY name";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    var adapter = new NpgsqlDataAdapter(cmd);
                    roomTypesTable = new DataTable();
                    adapter.Fill(roomTypesTable);
                }
            }
            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("Все типы");
            foreach (DataRow row in roomTypesTable.Rows)
                cmbFilterType.Items.Add(row["name"].ToString());
            if (cmbFilterType.Items.Count > 0) cmbFilterType.SelectedIndex = 0;
        }

        private void LoadRoomsData()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = @"
            SELECT 
                r.id,
                r.room_number,
                rt.name AS room_type_name,
                b.name AS building_name,
                r.floor,
                rt.capacity,
                rt.base_price_per_night AS base_price,
                CASE WHEN r.is_free = TRUE THEN 'Свободен' ELSE 'Занят' END AS status,
                r.building_id,
                r.room_type_id,
                r.is_free                
            FROM rooms r
            JOIN room_types rt ON r.room_type_id = rt.id
            JOIN buildings b ON r.building_id = b.id
            ORDER BY b.name, r.room_number";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    var adapter = new NpgsqlDataAdapter(cmd);
                    roomsTable = new DataTable();
                    adapter.Fill(roomsTable);
                    dataGridViewRooms.DataSource = roomsTable;
                    ApplyFilters();
                }
            }
        }

        private void ApplyFilters()
        {
            if (roomsTable == null) return;
            DataView dv = new DataView(roomsTable);
            string filter = "";
            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText) && searchText != txtSearch.PlaceholderText)
                filter += $"room_number LIKE '%{searchText}%'";
            if (cmbFilterBuilding.SelectedIndex > 0)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"building_name = '{cmbFilterBuilding.SelectedItem}'";
            }
            if (cmbFilterType.SelectedIndex > 0)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"room_type_name = '{cmbFilterType.SelectedItem}'";
            }
            if (cmbFilterStatus.SelectedIndex > 0)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"status = '{cmbFilterStatus.SelectedItem}'";
            }
            dv.RowFilter = filter;
            dataGridViewRooms.DataSource = dv;
            lblTitle.Text = $"Управление номерами ({dv.Count} из {roomsTable.Rows.Count})";
        }

        private void Filter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new RoomEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null)
            {
                MessageBox.Show("Выберите номер для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataRowView row = (DataRowView)dataGridViewRooms.CurrentRow.DataBoundItem;
            using (var editForm = new RoomEditForm(row))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRooms.CurrentRow == null)
            {
                MessageBox.Show("Выберите номер для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataRowView row = (DataRowView)dataGridViewRooms.CurrentRow.DataBoundItem;
            string roomNumber = row["room_number"].ToString();
            string building = row["building_name"].ToString();
            DialogResult result = MessageBox.Show($"Вы уверены, что хотите удалить номер {roomNumber} в корпусе {building}?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM rooms WHERE id = @id";
                        using (var cmd = new NpgsqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(row["id"]));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadData();
                    MessageBox.Show("Номер успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void ManageRoomsForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridViewRooms_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}