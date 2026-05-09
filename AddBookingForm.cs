using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace ConsoleApp3
{
    public partial class AddBookingForm : Form
    {
        private int currentUserId;

        public AddBookingForm(int userId = 0)
        {
            InitializeComponent();
            currentUserId = userId;
            ApplyTheme();
            LoadDropdownData();
            ThemeHelper.StyleGunaDateTimePicker(dtpCheckIn);
            ThemeHelper.StyleGunaDateTimePicker(dtpCheckOut);
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnAdd, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnCancel, isPrimary: false);
            ThemeHelper.StyleGunaComboBox(cmbClient);
            ThemeHelper.StyleGunaComboBox(cmbRoom);
            ThemeHelper.StyleGunaComboBox(cmbPartner);
            ThemeHelper.StyleGunaTextBox(txtCost, "Стоимость проживания");
            ThemeHelper.StyleGunaTextBox(txtNotes, "Примечания");
            ThemeHelper.StyleGunaLabel(lblClient, "Клиент:");
            ThemeHelper.StyleGunaLabel(lblRoom, "Номер:");
            ThemeHelper.StyleGunaLabel(lblPartner, "Партнёр:");
            ThemeHelper.StyleGunaLabel(lblCheckIn, "Дата заезда:");
            ThemeHelper.StyleGunaLabel(lblCheckOut, "Дата выезда:");
            ThemeHelper.StyleGunaLabel(lblCost, "Стоимость:");
            ThemeHelper.StyleGunaLabel(lblNotes, "Примечания:");

            btnAdd.Text = "Забронировать";
            btnCancel.Text = "Отмена";

            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);

            if (currentUserId != 0) // Для клиента скрываем выбор клиента
            {
                lblClient.Visible = false;
                cmbClient.Visible = false;
            }
        }

        private void LoadDropdownData()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                // Загрузка клиентов (только для админа)
                if (currentUserId == 0)
                {
                    string clientQuery = "SELECT id, first_name || ' ' || last_name as full_name FROM users WHERE role = 'клиент' ORDER BY full_name";
                    var da = new NpgsqlDataAdapter(clientQuery, conn);
                    var dt = new DataTable();
                    da.Fill(dt);
                    cmbClient.DisplayMember = "full_name";
                    cmbClient.ValueMember = "id";
                    cmbClient.DataSource = dt;
                }

                // Загрузка свободных номеров
                string roomQuery = @"
                    SELECT r.id, 
                           r.room_number || ' - ' || b.name || ' (' || rt.name || ')' as descr,
                           rt.base_price_per_night as price
                    FROM rooms r
                    JOIN buildings b ON r.building_id = b.id
                    JOIN room_types rt ON r.room_type_id = rt.id
                    WHERE r.is_free = true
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
            }
        }

        private void cmbRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoom.SelectedItem != null)
            {
                DataRowView row = (DataRowView)cmbRoom.SelectedItem;
                txtCost.Text = row["price"].ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (currentUserId == 0 && cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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

                if (!IsRoomAvailable(conn, Convert.ToInt32(cmbRoom.SelectedValue), dtpCheckIn.Value, dtpCheckOut.Value))
                {
                    MessageBox.Show("Номер занят на выбранные даты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int clientId = currentUserId == 0 ? Convert.ToInt32(cmbClient.SelectedValue) : currentUserId;
                int roomId = Convert.ToInt32(cmbRoom.SelectedValue);
                object partnerId = (cmbPartner.SelectedValue != null && cmbPartner.SelectedValue != DBNull.Value) ? cmbPartner.SelectedValue : DBNull.Value;

                string insertQuery = @"
                    INSERT INTO bookings 
                    (user_id, room_id, partner_id, accommodation_cost, notes, status, check_in_date, check_out_date) 
                    VALUES (@id_client, @id_room, @id_partner, @cost, @notes, 'забронировано', @checkin, @checkout)";

                using (var cmd = new NpgsqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id_client", clientId);
                    cmd.Parameters.AddWithValue("@id_room", roomId);
                    cmd.Parameters.AddWithValue("@id_partner", partnerId);
                    cmd.Parameters.AddWithValue("@cost", cost);
                    cmd.Parameters.AddWithValue("@notes", string.IsNullOrEmpty(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text);
                    cmd.Parameters.AddWithValue("@checkin", dtpCheckIn.Value);
                    cmd.Parameters.AddWithValue("@checkout", dtpCheckOut.Value);
                    cmd.ExecuteNonQuery();
                }

                UpdateRoomStatus(conn, roomId, false);
                MessageBox.Show("Бронирование успешно добавлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool IsRoomAvailable(NpgsqlConnection conn, int roomId, DateTime checkIn, DateTime checkOut)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM bookings 
                WHERE room_id = @roomId 
                AND status NOT IN ('отменено', 'выселен')
                AND (check_in_date, check_out_date) OVERLAPS (@checkin, @checkout)";
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.Parameters.AddWithValue("@checkin", checkIn);
                cmd.Parameters.AddWithValue("@checkout", checkOut);
                long count = (long)cmd.ExecuteScalar();
                return count == 0;
            }
        }

        private void UpdateRoomStatus(NpgsqlConnection conn, int roomId, bool isAvailable)
        {
            string query = "UPDATE rooms SET is_free = @available WHERE id = @roomId";
            using (var cmd = new NpgsqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@available", isAvailable);
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void panelButtons_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}