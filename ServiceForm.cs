using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace ConsoleApp3
{
    public partial class ServiceForm : Form
    {
        public ServiceForm()
        {
            InitializeComponent();
            LoadActiveBookings();
            LoadServices();
        }

        private void LoadActiveBookings()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, check_in_date, check_out_date FROM bookings WHERE status = 'заселен'";
                var da = new NpgsqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbBooking.DisplayMember = "id";
                cmbBooking.ValueMember = "id";
                cmbBooking.DataSource = dt;
            }
        }

        private void LoadServices()
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "SELECT id, name, price FROM services";
                var da = new NpgsqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbService.DisplayMember = "name";
                cmbService.ValueMember = "id";
                cmbService.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbBooking.SelectedValue == null || cmbService.SelectedValue == null)
            {
                MessageBox.Show("Выберите бронирование и услугу");
                return;
            }
            int bookingId = Convert.ToInt32(cmbBooking.SelectedValue);
            int serviceId = Convert.ToInt32(cmbService.SelectedValue);
            int quantity = (int)numQuantity.Value;

            using (var conn = Database.GetConnection())
            {
                conn.Open();
                // Вставка в booking_services
                string insert = @"
                    INSERT INTO booking_services (booking_id, service_id, quantity, service_date)
                    VALUES (@bid, @sid, @qty, CURRENT_DATE)";
                using (var cmd = new NpgsqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@bid", bookingId);
                    cmd.Parameters.AddWithValue("@sid", serviceId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.ExecuteNonQuery();
                }

                // Обновление сумм в bookings
                string update = @"
                    UPDATE bookings 
                    SET extra_services_cost = extra_services_cost + (SELECT price * @qty FROM services WHERE id = @sid),
                        total_paid = accommodation_cost + extra_services_cost - discount_amount
                    WHERE id = @bid";
                using (var cmd = new NpgsqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@bid", bookingId);
                    cmd.Parameters.AddWithValue("@sid", serviceId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Услуга добавлена");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ServiceForm_Load(object sender, EventArgs e)
        {

        }
    }
}