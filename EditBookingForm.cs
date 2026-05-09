using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ConsoleApp3
{
    public partial class EditBookingForm : Form
    {
        private int bookingId;

        public EditBookingForm(int bookingId)
        {
            InitializeComponent();
            this.bookingId = bookingId;
            ApplyTheme();
            LoadBookingData();
            LoadDropdownData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnSave, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnCancel, isPrimary: false);
            ThemeHelper.StyleGunaComboBox(cmbRoom);
            ThemeHelper.StyleGunaComboBox(cmbPartner);
            ThemeHelper.StyleGunaComboBox(cmbStatus);
            ThemeHelper.StyleGunaTextBox(txtCost, "Стоимость проживания");
            ThemeHelper.StyleGunaTextBox(txtNotes, "Примечания");
            ThemeHelper.StyleGunaDateTimePicker(dtpCheckIn);
            ThemeHelper.StyleGunaDateTimePicker(dtpCheckOut);

            ThemeHelper.StyleGunaLabel(lblRoom, "Номер:");
            ThemeHelper.StyleGunaLabel(lblPartner, "Партнёр:");
            ThemeHelper.StyleGunaLabel(lblCheckIn, "Дата заезда:");
            ThemeHelper.StyleGunaLabel(lblCheckOut, "Дата выезда:");
            ThemeHelper.StyleGunaLabel(lblCost, "Стоимость:");
            ThemeHelper.StyleGunaLabel(lblNotes, "Примечания:");
            ThemeHelper.StyleGunaLabel(lblStatus, "Статус:");

            btnSave.Text = "Сохранить";
            btnCancel.Text = "Отмена";
            Text = "Редактирование бронирования";
        }

        private void LoadBookingData()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT room_id, partner_id, accommodation_cost, notes, status, check_in_date, check_out_date
                    FROM bookings
                    WHERE id = @id";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int roomId = reader.GetInt32(0);
                            int? partnerId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1);
                            decimal cost = reader.GetDecimal(2);
                            string notes = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            string status = reader.GetString(4);
                            DateTime checkIn = reader.GetDateTime(5);
                            DateTime checkOut = reader.GetDateTime(6);

                            txtCost.Text = cost.ToString("0.00");
                            txtNotes.Text = notes;
                            dtpCheckIn.Value = checkIn;
                            dtpCheckOut.Value = checkOut;

                            // сохраним IDs для последующего выбора в комбобоксах
                            this.Tag = new { RoomId = roomId, PartnerId = partnerId, Status = status };
                        }
                    }
                }
            }
        }

        private void LoadDropdownData()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                // Загрузка номеров
                string roomQuery = @"
                    SELECT r.id, 
                           r.room_number || ' - ' || b.name || ' (' || rt.name || ')' as descr,
                           rt.base_price_per_night as price
                    FROM rooms r
                    JOIN buildings b ON r.building_id = b.id
                    JOIN room_types rt ON r.room_type_id = rt.id
                    ORDER BY b.name, r.room_number";
                var daRoom = new NpgsqlDataAdapter(roomQuery, conn);
                var dtRoom = new DataTable();
                daRoom.Fill(dtRoom);
                cmbRoom.DisplayMember = "descr";
                cmbRoom.ValueMember = "id";
                cmbRoom.DataSource = dtRoom;

                // Загрузка партнёров
                string partnerQuery = "SELECT id, org_name FROM partners ORDER BY org_name";
                var daPartner = new NpgsqlDataAdapter(partnerQuery, conn);
                var dtPartner = new DataTable();
                daPartner.Fill(dtPartner);
                DataRow emptyRow = dtPartner.NewRow();
                emptyRow["id"] = DBNull.Value;
                emptyRow["org_name"] = "(без партнера)";
                dtPartner.Rows.InsertAt(emptyRow, 0);
                cmbPartner.DisplayMember = "org_name";
                cmbPartner.ValueMember = "id";
                cmbPartner.DataSource = dtPartner;

                // Статусы
                cmbStatus.Items.Clear();
                cmbStatus.Items.AddRange(new string[] { "забронировано", "заселен", "выселен", "отменено" });
            }

            // Установка выбранных значений
            var data = (dynamic)this.Tag;
            if (data != null)
            {
                foreach (DataRowView item in cmbRoom.Items)
                {
                    if (Convert.ToInt32(item["id"]) == data.RoomId)
                    {
                        cmbRoom.SelectedItem = item;
                        break;
                    }
                }
                if (data.PartnerId != null)
                {
                    foreach (DataRowView item in cmbPartner.Items)
                    {
                        if (item["id"] != DBNull.Value && Convert.ToInt32(item["id"]) == data.PartnerId)
                        {
                            cmbPartner.SelectedItem = item;
                            break;
                        }
                    }
                }
                else
                {
                    cmbPartner.SelectedIndex = 0;
                }
                cmbStatus.SelectedItem = data.Status;
            }
        }

        private void cmbRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoom.SelectedItem is DataRowView row)
            {
                txtCost.Text = row["price"].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbRoom.SelectedValue == null)
            {
                MessageBox.Show("Выберите номер", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost <= 0)
            {
                MessageBox.Show("Введите корректную стоимость", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCost.Focus();
                return;
            }
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Дата выселения должна быть позже даты заселения", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                if (!IsRoomAvailable(conn, Convert.ToInt32(cmbRoom.SelectedValue), dtpCheckIn.Value, dtpCheckOut.Value, bookingId))
                {
                    MessageBox.Show("Номер занят на выбранные даты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int roomId = Convert.ToInt32(cmbRoom.SelectedValue);
                object partnerId = (cmbPartner.SelectedValue != null && cmbPartner.SelectedValue != DBNull.Value)
                                    ? cmbPartner.SelectedValue
                                    : DBNull.Value;
                string status = cmbStatus.SelectedItem?.ToString() ?? "забронировано";

                string updateQuery = @"
                    UPDATE bookings 
                    SET room_id = @roomId,
                        partner_id = @partnerId,
                        accommodation_cost = @cost,
                        notes = @notes,
                        status = @status,
                        check_in_date = @checkIn,
                        check_out_date = @checkOut
                    WHERE id = @id";
                using (var cmd = new NpgsqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@partnerId", partnerId);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@checkIn", dtpCheckIn.Value);
                    cmd.Parameters.AddWithValue("@checkOut", dtpCheckOut.Value);
                    cmd.Parameters.AddWithValue("@id", bookingId);
                    cmd.ExecuteNonQuery();
                }

                UpdateRoomStatusIfNeeded(conn, roomId, status);
                MessageBox.Show("Изменения сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool IsRoomAvailable(NpgsqlConnection conn, int roomId, DateTime checkIn, DateTime checkOut, int excludeBookingId)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM bookings 
                WHERE room_id = @roomId 
                AND id != @excludeId
                AND status NOT IN ('отменено', 'выселен')
                AND (check_in_date, check_out_date) OVERLAPS (@checkIn, @checkOut)";
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.Parameters.AddWithValue("@excludeId", excludeBookingId);
                cmd.Parameters.AddWithValue("@checkIn", checkIn);
                cmd.Parameters.AddWithValue("@checkOut", checkOut);
                long count = (long)cmd.ExecuteScalar();
                return count == 0;
            }
        }

        private void UpdateRoomStatusIfNeeded(NpgsqlConnection conn, int roomId, string newStatus)
        {
            bool isFree = (newStatus == "выселен" || newStatus == "отменено");
            string sql = "UPDATE rooms SET is_free = @free WHERE id = @roomId";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@free", isFree);
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}