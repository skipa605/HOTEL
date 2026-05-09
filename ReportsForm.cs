using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace ConsoleApp3
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            cmbReportType.SelectedIndex = 0;
            dtpStart.Value = DateTime.Now.AddMonths(-1);
            dtpEnd.Value = DateTime.Now;
            GenerateReport();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            string reportType = cmbReportType.SelectedItem.ToString();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string query = "";

                if (reportType == "Финансовый отчёт")
                {
                    query = @"
                        SELECT 
                            TO_CHAR(check_in_date, 'YYYY-MM') AS month,
                            COUNT(*) AS total_bookings,
                            SUM(accommodation_cost) AS total_accommodation,
                            SUM(extra_services_cost) AS total_services,
                            SUM(total_paid) AS total_income
                        FROM bookings
                        WHERE status IN ('заселен','выселен')
                          AND check_in_date BETWEEN @start AND @end
                        GROUP BY TO_CHAR(check_in_date, 'YYYY-MM')
                        ORDER BY month DESC";
                }
                else if (reportType == "Загрузка номеров")
                {
                    query = @"
                        SELECT b.name AS building, rt.name AS room_type, 
                               COUNT(r.id) AS total_rooms,
                               SUM(CASE WHEN r.is_free = false THEN 1 ELSE 0 END) AS occupied,
                               ROUND(100.0 * SUM(CASE WHEN r.is_free = false THEN 1 ELSE 0 END) / COUNT(r.id), 2) AS occupancy_percent
                        FROM rooms r
                        JOIN buildings b ON r.building_id = b.id
                        JOIN room_types rt ON r.room_type_id = rt.id
                        GROUP BY b.name, rt.name
                        ORDER BY b.name, rt.name";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        var da = new NpgsqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvReport.DataSource = dt;
                    }
                    return;
                }
                else if (reportType == "Статистика услуг")
                {
                    query = @"
                        SELECT s.name AS service, s.type, 
                               COUNT(bs.id) AS orders,
                               SUM(bs.quantity) AS total_quantity,
                               SUM(bs.quantity * s.price) AS total_revenue
                        FROM booking_services bs
                        JOIN services s ON bs.service_id = s.id
                        WHERE bs.service_date BETWEEN @start AND @end
                        GROUP BY s.id, s.name, s.type
                        ORDER BY total_revenue DESC";
                }
                else
                {
                    MessageBox.Show("Неизвестный тип отчёта");
                    return;
                }

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                    cmd.Parameters.AddWithValue("@end", dtpEnd.Value.Date);
                    var da = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReport.DataSource = dt;
                }
            }
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {

        }
    }
}