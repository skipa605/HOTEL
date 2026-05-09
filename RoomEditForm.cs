using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ConsoleApp3
{
    public partial class RoomEditForm : Form
    {
        private DataRowView roomData;

        public RoomEditForm(DataRowView row = null)
        {
            InitializeComponent();
            roomData = row;
            ApplyTheme();
            LoadComboBoxes();
            if (roomData != null)
                LoadRoomData();
            else
                Text = "Добавление номера";
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnSave, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnCancel, isPrimary: false);
            ThemeHelper.StyleGunaTextBox(txtRoomNumber, "Номер комнаты");
            ThemeHelper.StyleGunaTextBox(txtPrice, "Цена за ночь");
            ThemeHelper.StyleGunaComboBox(cmbBuilding);
            ThemeHelper.StyleGunaComboBox(cmbRoomType);
            ThemeHelper.StyleGunaLabel(lblTitle, isTitle: true);
            ThemeHelper.StyleGunaLabel(lblRoomNumber);
            ThemeHelper.StyleGunaLabel(lblBuilding);
            ThemeHelper.StyleGunaLabel(lblRoomType);
            ThemeHelper.StyleGunaLabel(lblFloor);
            ThemeHelper.StyleGunaLabel(lblStatus);
            ThemeHelper.StyleGunaLabel(lblPrice);
            ThemeHelper.StyleGunaCheckBox(chkAvailable);
            ThemeHelper.StyleGunaNumericUpDown(numFloor);

            btnSave.Text = "Сохранить";
            btnCancel.Text = "Отмена";
            lblTitle.Text = roomData == null ? "Добавление номера" : "Редактирование номера";
            lblRoomNumber.Text = "Номер комнаты:";
            lblBuilding.Text = "Корпус:";
            lblRoomType.Text = "Тип номера:";
            lblFloor.Text = "Этаж:";
            lblStatus.Text = "Статус:";
            lblPrice.Text = "Цена за ночь:";
            chkAvailable.Text = "Свободен";
        }

        private void LoadComboBoxes()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                // Корпуса
                var dtBuildings = new DataTable();
                using (var cmd = new NpgsqlCommand("SELECT id, name FROM buildings ORDER BY name", conn))
                using (var da = new NpgsqlDataAdapter(cmd))
                    da.Fill(dtBuildings);
                cmbBuilding.DisplayMember = "name";
                cmbBuilding.ValueMember = "id";
                cmbBuilding.DataSource = dtBuildings;

                // Типы номеров
                var dtRoomTypes = new DataTable();
                using (var cmd = new NpgsqlCommand("SELECT id, name, base_price_per_night FROM room_types ORDER BY name", conn))
                using (var da = new NpgsqlDataAdapter(cmd))
                    da.Fill(dtRoomTypes);
                cmbRoomType.DisplayMember = "name";
                cmbRoomType.ValueMember = "id";
                cmbRoomType.DataSource = dtRoomTypes;
            }

            // При редактировании: выбираем нужные элементы по ID (используем значения из roomData)
            if (roomData != null)
            {
                // building_id
                int buildingId = Convert.ToInt32(roomData["building_id"]);
                foreach (DataRowView item in cmbBuilding.Items)
                    if (Convert.ToInt32(item["id"]) == buildingId) { cmbBuilding.SelectedItem = item; break; }
                // room_type_id
                int roomTypeId = Convert.ToInt32(roomData["room_type_id"]);
                foreach (DataRowView item in cmbRoomType.Items)
                    if (Convert.ToInt32(item["id"]) == roomTypeId) { cmbRoomType.SelectedItem = item; break; }
            }
        }

        private void LoadRoomData()
        {
            txtRoomNumber.Text = roomData["room_number"].ToString();
            numFloor.Value = Convert.ToDecimal(roomData["floor"]);
            chkAvailable.Checked = Convert.ToBoolean(roomData["is_free"]);
            // base_price (из запроса)
            txtPrice.Text = Convert.ToDecimal(roomData["base_price"]).ToString("0.00");
        }

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoomType.SelectedItem != null)
            {
                DataRowView row = (DataRowView)cmbRoomType.SelectedItem;
                if (row["base_price_per_night"] != DBNull.Value)
                    txtPrice.Text = Convert.ToDecimal(row["base_price_per_night"]).ToString("0.00");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Введите номер комнаты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbBuilding.SelectedValue == null)
            {
                MessageBox.Show("Выберите корпус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbRoomType.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип номера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    if (roomData == null) // Добавление
                    {
                        string sql = @"INSERT INTO rooms (room_number, building_id, room_type_id, floor, is_free)
                                       VALUES (@num, @bid, @tid, @floor, @free)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@num", txtRoomNumber.Text.Trim());
                            cmd.Parameters.AddWithValue("@bid", cmbBuilding.SelectedValue);
                            cmd.Parameters.AddWithValue("@tid", cmbRoomType.SelectedValue);
                            cmd.Parameters.AddWithValue("@floor", numFloor.Value);
                            cmd.Parameters.AddWithValue("@free", chkAvailable.Checked);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else // Редактирование
                    {
                        string sql = @"UPDATE rooms 
                                       SET room_number = @num,
                                           building_id = @bid,
                                           room_type_id = @tid,
                                           floor = @floor,
                                           is_free = @free
                                       WHERE id = @id";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@num", txtRoomNumber.Text.Trim());
                            cmd.Parameters.AddWithValue("@bid", cmbBuilding.SelectedValue);
                            cmd.Parameters.AddWithValue("@tid", cmbRoomType.SelectedValue);
                            cmd.Parameters.AddWithValue("@floor", numFloor.Value);
                            cmd.Parameters.AddWithValue("@free", chkAvailable.Checked);
                            cmd.Parameters.AddWithValue("@id", roomData["id"]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}