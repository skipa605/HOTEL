using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Npgsql;
using Guna.UI2.WinForms;

namespace ConsoleApp3
{
    public partial class MainForm : Form
    {
        private NpgsqlConnection connection;
        private DataTable dataTable;
        private int currentUserId;
        private string currentUserRole;

        // Guna‑контролы
        private Guna2DataGridView dgvBookings;
        private Chart chartStats;
        private Guna2ComboBox cmbStatusFilter;
        private Guna2TextBox txtSearch;
        private Guna2Button btnAdd, btnEdit, btnDelete, btnRefresh, btnExit;
        private Guna2Button btnManageRooms, btnManageUsers, btnReports;
        private Guna2HtmlLabel lblStatusInfo;
        private SplitContainer splitContainer;

        public MainForm(int userId, string userRole)
        {
            currentUserId = userId;
            currentUserRole = userRole;
            connection = Database.GetConnection();
            InitializeComponent();
            BuildLayout();
            this.Load += MainForm_Load;
            ApplyPermissions();
            LoadData();
        }

        private void BuildLayout()
        {
            // Основной контейнер
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = ThemeHelper.BackgroundLight
            };
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // SplitContainer (таблица + график)
            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 620,
                SplitterWidth = 6,
                BackColor = ThemeHelper.SoftColor
            };
            splitContainer.Panel1.Padding = new Padding(5);
            splitContainer.Panel2.Padding = new Padding(5);

            // Guna2DataGridView
            dgvBookings = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ThemeHelper.StyleGunaDataGridView(dgvBookings);
            splitContainer.Panel1.Controls.Add(dgvBookings);

            mainLayout.Controls.Add(splitContainer, 0, 0);

            // Нижняя панель
            Guna2Panel bottomCard = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 200,
                Margin = new Padding(0, 10, 0, 0),
                Padding = new Padding(12)
            };
            ThemeHelper.StyleGunaPanel(bottomCard, withShadow: true);

            // Вертикальное расположение для строк
            TableLayoutPanel bottomLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(5)
            };
            bottomLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bottomLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            bottomLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Строка 1: фильтры
            FlowLayoutPanel filterPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10),
                WrapContents = false
            };
            var lblStatus = new Guna2HtmlLabel { Text = "Статус:", Width = 45, TextAlignment = ContentAlignment.MiddleLeft };
            ThemeHelper.StyleGunaLabel(lblStatus);
            filterPanel.Controls.Add(lblStatus);

            cmbStatusFilter = new Guna2ComboBox { Width = 130 };
            ThemeHelper.StyleGunaComboBox(cmbStatusFilter);
            cmbStatusFilter.Items.AddRange(new object[] { "Все", "забронировано", "заселен", "выселен", "отменено" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            filterPanel.Controls.Add(cmbStatusFilter);

            var lblSearch = new Guna2HtmlLabel { Text = "Поиск:", Width = 45, TextAlignment = ContentAlignment.MiddleLeft };
            ThemeHelper.StyleGunaLabel(lblSearch);
            filterPanel.Controls.Add(lblSearch);

            txtSearch = new Guna2TextBox { Width = 200 };
            ThemeHelper.StyleGunaTextBox(txtSearch, "ID или примечания");
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            filterPanel.Controls.Add(txtSearch);

            btnRefresh = new Guna2Button { Text = "Обновить", Width = 95 };
            ThemeHelper.StyleGunaButton(btnRefresh, isPrimary: false);
            btnRefresh.Click += (s, e) => LoadData();
            filterPanel.Controls.Add(btnRefresh);

            lblStatusInfo = new Guna2HtmlLabel { Text = "Готово", Margin = new Padding(10, 0, 0, 0), AutoSize = true };
            ThemeHelper.StyleGunaLabel(lblStatusInfo);
            filterPanel.Controls.Add(lblStatusInfo);

            bottomLayout.Controls.Add(filterPanel, 0, 0);

            // Строка 2: основные кнопки
            FlowLayoutPanel actionPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10),
                WrapContents = false
            };
            btnAdd = new Guna2Button { Text = "Добавить", Width = 130 };
            ThemeHelper.StyleGunaButton(btnAdd, isPrimary: true);
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Guna2Button { Text = "Редактировать", Width = 140 };
            ThemeHelper.StyleGunaButton(btnEdit, isPrimary: false);
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Guna2Button { Text = "Удалить", Width = 130 };
            ThemeHelper.StyleGunaButton(btnDelete, isPrimary: false);
            btnDelete.Click += BtnDelete_Click;

            btnExit = new Guna2Button { Text = "Выход", Width = 100 };
            ThemeHelper.StyleGunaButton(btnExit, isPrimary: false);
            btnExit.Click += (s, e) => Application.Exit();

            actionPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnExit });
            bottomLayout.Controls.Add(actionPanel, 0, 1);

            // Строка 3: административные кнопки (без гистограмм)
            FlowLayoutPanel adminPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                WrapContents = false
            };
            btnManageRooms = new Guna2Button { Text = "Управление номерами", Width = 200 };
            ThemeHelper.StyleGunaButton(btnManageRooms, isPrimary: false);
            btnManageRooms.Click += BtnManageRooms_Click;

            btnManageUsers = new Guna2Button { Text = "Управление пользователями", Width = 220 };
            ThemeHelper.StyleGunaButton(btnManageUsers, isPrimary: false);
            btnManageUsers.Click += BtnManageUsers_Click;

            btnReports = new Guna2Button { Text = "Отчёты", Width = 110 };
            ThemeHelper.StyleGunaButton(btnReports, isPrimary: false);
            btnReports.Click += BtnReports_Click;

            adminPanel.Controls.AddRange(new Control[] { btnManageRooms, btnManageUsers, btnReports });
            bottomLayout.Controls.Add(adminPanel, 0, 2);

            bottomCard.Controls.Add(bottomLayout);
            mainLayout.Controls.Add(bottomCard, 0, 1);
            this.Controls.Add(mainLayout);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Создаём Chart стандартный (Guna нет, оставляем обычный)
            chartStats = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderlineColor = ThemeHelper.AccentLight
            };
            ChartArea area = new ChartArea("MainArea")
            {
                BackColor = Color.White,
                BorderColor = ThemeHelper.SoftColor,
                BorderWidth = 1
            };
            chartStats.ChartAreas.Add(area);
            Legend legend = new Legend("Legend") { Docking = Docking.Bottom };
            chartStats.Legends.Add(legend);
            chartStats.Titles.Add(new Title("Статистика бронирований", Docking.Top,
                new Font("Segoe UI", 12, FontStyle.Bold), ThemeHelper.DeepColor));

            splitContainer.Panel2.Controls.Add(chartStats);
            BuildDefaultChart();
        }

        private void ApplyPermissions()
        {
            bool isAdmin = currentUserRole == "админ";
            bool isAccountant = currentUserRole == "бухгалтер";
            btnManageRooms.Visible = isAdmin;
            btnManageUsers.Visible = isAdmin;
            btnReports.Visible = isAdmin || isAccountant;
            if (currentUserRole == "клиент")
            {
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void LoadData()
        {
            try
            {
                connection.Open();
                string query = (currentUserRole == "клиент") ?
                    "SELECT * FROM bookings WHERE user_id = @userId ORDER BY check_in_date DESC" :
                    "SELECT * FROM bookings ORDER BY check_in_date DESC";
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    if (currentUserRole == "клиент")
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                    var da = new NpgsqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    da.Fill(dataTable);
                    dgvBookings.DataSource = dataTable;
                }
                if (chartStats != null) BuildDefaultChart();
                ApplyFilter();
                lblStatusInfo.Text = $"✅ Загружено {dataTable.Rows.Count} записей";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                lblStatusInfo.Text = "❌ Ошибка загрузки данных";
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
        }

        private void BuildDefaultChart()
        {
            if (chartStats == null) return;
            chartStats.Series.Clear();
            var series = new Series("Количество бронирований") { ChartType = SeriesChartType.Column };
            string q = @"
                SELECT 
                    CASE 
                        WHEN accommodation_cost <= 5000 THEN '0-5000'
                        WHEN accommodation_cost <= 10000 THEN '5000-10000'
                        WHEN accommodation_cost <= 20000 THEN '10000-20000'
                        ELSE '20000+'
                    END AS range,
                    COUNT(*) as cnt
                FROM bookings";
            if (currentUserRole == "клиент") q += " WHERE user_id = @userId";
            q += " GROUP BY range ORDER BY range";
            using (var cmd = new NpgsqlCommand(q, connection))
            {
                if (currentUserRole == "клиент")
                    cmd.Parameters.AddWithValue("@userId", currentUserId);
                connection.Open();
                var da = new NpgsqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                connection.Close();
                foreach (DataRow row in dt.Rows)
                    series.Points.AddXY(row["range"].ToString(), Convert.ToInt32(row["cnt"]));
            }
            series.Color = ThemeHelper.PrimaryColor;
            chartStats.Series.Add(series);
            if (chartStats.Titles.Count > 0)
                chartStats.Titles[0].Text = "Распределение бронирований по стоимости";
        }

        private void ApplyFilter()
        {
            if (dataTable == null) return;
            DataView dv = new DataView(dataTable);
            string filter = "";
            if (cmbStatusFilter.SelectedIndex > 0)
                filter = $"status = '{cmbStatusFilter.SelectedItem}'";
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                string search = txtSearch.Text.Replace("'", "''");
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"(notes LIKE '%{search}%' OR CAST(id AS TEXT) LIKE '%{search}%')";
            }
            dv.RowFilter = filter;
            dgvBookings.DataSource = dv;
            lblStatusInfo.Text = $"Отфильтровано: {dv.Count} из {dataTable.Rows.Count}";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddBookingForm(currentUserId))
            {
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int bookingId = Convert.ToInt32(dgvBookings.CurrentRow.Cells["id"].Value);
            using (var editForm = new EditBookingForm(bookingId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                    LoadData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvBookings.CurrentRow.Cells["id"].Value);
            if (MessageBox.Show("Удалить выбранное бронирование?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    connection.Open();
                    using (var cmd = new NpgsqlCommand("DELETE FROM bookings WHERE id = @id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
                finally { if (connection.State == ConnectionState.Open) connection.Close(); }
            }
        }

        private void BtnManageRooms_Click(object sender, EventArgs e)
        {
            if (currentUserRole != "админ") { MessageBox.Show("Доступ только администраторам"); return; }
            using (var form = new ManageRoomsForm())
                form.ShowDialog();
            LoadData();
        }

        private void BtnManageUsers_Click(object sender, EventArgs e)
        {
            if (currentUserRole != "админ") { MessageBox.Show("Доступ только администраторам"); return; }
            using (var form = new ManageUsersForm())
                form.ShowDialog();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            if (currentUserRole != "админ" && currentUserRole != "бухгалтер") { MessageBox.Show("Недостаточно прав"); return; }
            using (var form = new otchetForm(currentUserId, currentUserRole))
                form.ShowDialog();
        }
    }
}