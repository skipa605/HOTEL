using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Npgsql;

namespace ConsoleApp3
{
    public partial class otchetForm : Form
    {
        private int currentUserId;
        private string currentUserRole;

        public otchetForm(int userId, string userRole)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserRole = userRole;
            ApplyTheme();
            LoadReportTypes();
            SetDefaultDates();
            LoadUserInfo();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.StyleGunaButton(btnGenerate, isPrimary: true);
            ThemeHelper.StyleGunaButton(btnExportCsv, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnExportHtml, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnPrint, isPrimary: false);
            ThemeHelper.StyleGunaButton(btnClose, isPrimary: false);
            ThemeHelper.StyleGunaComboBox(cmbReportType);
            ThemeHelper.StyleGunaDateTimePicker(dtpStartDate);
            ThemeHelper.StyleGunaDateTimePicker(dtpEndDate);
            ThemeHelper.StyleGunaDataGridView(dataGridViewReports);
            ThemeHelper.StyleGunaLabel(lblUserInfo);
            ThemeHelper.StyleGunaLabel(lblSummary);

            btnGenerate.Text = "Сформировать";
            btnExportCsv.Text = "Экспорт CSV";
            btnExportHtml.Text = "Экспорт HTML";
            btnPrint.Text = "Печать";
            btnClose.Text = "Закрыть";

            btnGenerate.Click += btnGenerate_Click;
            btnExportCsv.Click += btnExportCsv_Click;
            btnExportHtml.Click += btnExportHtml_Click;
            btnPrint.Click += btnPrint_Click;
            btnClose.Click += btnClose_Click;
        }

        private void LoadUserInfo()
        {
            string roleName = currentUserRole == "админ" ? "Администратор" : "Бухгалтер";
            lblUserInfo.Text = $"{roleName} | ID: {currentUserId} | {DateTime.Now:dd.MM.yyyy HH:mm}";
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
            {
                "Загрузка номеров",
                "Доход по типам номеров",
                "Популярность корпусов"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private void SetDefaultDates()
        {
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            dtpEndDate.Value = DateTime.Now;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = BuildQuery();
                if (string.IsNullOrEmpty(query))
                {
                    MessageBox.Show("Выберите тип отчёта", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var conn = Database.GetConnection())
                {
                    conn.Open();
                    var da = new NpgsqlDataAdapter(query, conn);
                    var dt = new DataTable();
                    da.Fill(dt);

                    dataGridViewReports.DataSource = dt;
                    dataGridViewReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    lblSummary.Text = $"Записей: {dt.Rows.Count} | Период: {dtpStartDate.Value:dd.MM.yyyy} - {dtpEndDate.Value:dd.MM.yyyy}";
                    BuildChart(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildQuery()
        {
            string reportType = cmbReportType.SelectedItem?.ToString() ?? "";
            string start = dtpStartDate.Value.ToString("yyyy-MM-dd");
            string end = dtpEndDate.Value.ToString("yyyy-MM-dd");

            switch (reportType)
            {
                case "Загрузка номеров":
                    return $@"
                        SELECT r.room_number AS Номер, COUNT(b.id) AS Бронирований
                        FROM bookings b
                        JOIN rooms r ON b.room_id = r.id
                        WHERE b.check_in_date >= '{start}' AND b.check_out_date <= '{end}'
                        GROUP BY r.room_number
                        ORDER BY Бронирований DESC";
                case "Доход по типам номеров":
                    return $@"
                        SELECT rt.name AS Тип_номера, SUM(b.accommodation_cost) AS Доход
                        FROM bookings b
                        JOIN rooms r ON b.room_id = r.id
                        JOIN room_types rt ON r.room_type_id = rt.id
                        WHERE b.check_in_date >= '{start}' AND b.check_out_date <= '{end}'
                        GROUP BY rt.name";
                case "Популярность корпусов":
                    return $@"
                        SELECT bld.name AS Корпус, COUNT(bk.id) AS Бронирований
                        FROM bookings bk
                        JOIN rooms r ON bk.room_id = r.id
                        JOIN buildings bld ON r.building_id = bld.id
                        WHERE bk.check_in_date >= '{start}' AND bk.check_out_date <= '{end}'
                        GROUP BY bld.name";
                default:
                    return "";
            }
        }

        private void BuildChart(DataTable dt)
        {
            chartReport.Series.Clear();
            chartReport.Titles.Clear();
            if (chartReport.ChartAreas.Count == 0)
                chartReport.ChartAreas.Add(new ChartArea());

            if (dt == null || dt.Rows.Count == 0 || dt.Columns.Count < 2)
                return;

            Series series = new Series
            {
                Name = "Отчёт",
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Double,
                Color = ThemeHelper.PrimaryColor,
                BorderWidth = 1,
                ShadowOffset = 1
            };
            series["PointWidth"] = "0.6"; // ширина столбцов

            string xColumn = dt.Columns[0].ColumnName;
            string yColumn = dt.Columns[1].ColumnName;

            foreach (DataRow row in dt.Rows)
            {
                double yValue = Convert.ToDouble(row[yColumn]);
                series.Points.AddXY(row[xColumn].ToString(), yValue);
            }

            chartReport.Series.Add(series);
            chartReport.ChartAreas[0].AxisX.Title = xColumn;
            chartReport.ChartAreas[0].AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            chartReport.ChartAreas[0].AxisY.Title = yColumn;
            chartReport.ChartAreas[0].AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            chartReport.ChartAreas[0].AxisX.Interval = 1;
            chartReport.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartReport.Titles.Add($"Статистика за период: {dtpStartDate.Value:dd.MM.yyyy} - {dtpEndDate.Value:dd.MM.yyyy}");
            chartReport.Titles[0].Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);
            chartReport.Titles[0].ForeColor = ThemeHelper.DeepColor;
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.Title = "Экспорт отчёта в CSV";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToCsv(sfd.FileName);
                        MessageBox.Show("Экспорт завершён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportToCsv(string fileName)
        {
            using (StreamWriter sw = new StreamWriter(fileName, false, Encoding.UTF8))
            {
                for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                {
                    sw.Write(dataGridViewReports.Columns[i].HeaderText);
                    if (i < dataGridViewReports.Columns.Count - 1) sw.Write(";");
                }
                sw.WriteLine();

                foreach (DataGridViewRow row in dataGridViewReports.Rows)
                {
                    for (int i = 0; i < dataGridViewReports.Columns.Count; i++)
                    {
                        sw.Write(row.Cells[i].Value?.ToString()?.Replace(";", ",") ?? "");
                        if (i < dataGridViewReports.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();
                }
            }
        }

        private void btnExportHtml_Click(object sender, EventArgs e)
        {
            if (dataGridViewReports.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "HTML файлы (*.html)|*.html";
                sfd.Title = "Экспорт отчёта в HTML";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToHtml(sfd.FileName);
                        MessageBox.Show("Экспорт завершён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportToHtml(string fileName)
        {
            string reportName = cmbReportType.SelectedItem?.ToString() ?? "Отчёт";
            string period = $"{dtpStartDate.Value:dd.MM.yyyy} - {dtpEndDate.Value:dd.MM.yyyy}";
            string dateGenerated = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            StringBuilder html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='ru'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='UTF-8'>");
            html.AppendLine($"<title>{reportName} | Гостиничный комплекс</title>");
            html.AppendLine(@"<style>
                body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 40px; background-color: #f5f7fa; color: #1e2a3a; }
                .container { max-width: 1200px; margin: 0 auto; background: white; border-radius: 0; box-shadow: 0 2px 10px rgba(0,0,0,0.05); border: 1px solid #34D0BA; }
                .header { background: #00685A; color: white; padding: 20px; text-align: center; border-bottom: 3px solid #34D0BA; }
                .header h1 { margin: 0; font-size: 24px; }
                .header p { margin: 5px 0 0; opacity: 0.8; }
                .info { background: #eef0f5; padding: 15px; border-bottom: 1px solid #34D0BA; display: flex; justify-content: space-between; flex-wrap: wrap; }
                .info div { font-size: 14px; }
                table { width: 100%; border-collapse: collapse; margin: 20px 0; }
                th { background: #1E786C; color: white; padding: 12px; text-align: center; font-weight: bold; border: 1px solid #34D0BA; }
                td { padding: 10px; text-align: center; border: 1px solid #ccc; }
                tr:nth-child(even) { background-color: #f9fbfb; }
                tr:hover { background-color: #e8f3f0; }
                .footer { text-align: center; padding: 15px; font-size: 12px; color: #666; border-top: 1px solid #34D0BA; margin-top: 20px; }
            </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("<div class='container'>");
            html.AppendLine($"<div class='header'><h1>{reportName}</h1><p>Гостиничный комплекс</p></div>");
            html.AppendLine($"<div class='info'><div><strong>Период:</strong> {period}</div><div><strong>Дата формирования:</strong> {dateGenerated}</div><div><strong>Пользователь:</strong> {currentUserRole} (ID: {currentUserId})</div></div>");

            html.AppendLine("<table>");
            html.AppendLine("<thead><tr>");
            foreach (DataGridViewColumn col in dataGridViewReports.Columns)
                html.AppendLine($"<th>{col.HeaderText}</th>");
            html.AppendLine("</tr></thead><tbody>");

            foreach (DataGridViewRow row in dataGridViewReports.Rows)
            {
                if (row.IsNewRow) continue;
                html.AppendLine("<tr>");
                foreach (DataGridViewCell cell in row.Cells)
                    html.AppendLine($"<td>{cell.Value?.ToString() ?? ""}</td>");
                html.AppendLine("</tr>");
            }

            html.AppendLine("</tbody></table>");
            html.AppendLine($"<div class='footer'>Всего записей: {dataGridViewReports.Rows.Count} | Сформировано программой «Гостиничный комплекс»</div>");
            html.AppendLine("</div></body></html>");

            File.WriteAllText(fileName, html.ToString(), Encoding.UTF8);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Функция печати будет добавлена в следующей версии.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tableLayoutMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}