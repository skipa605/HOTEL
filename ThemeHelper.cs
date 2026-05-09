using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ConsoleApp3
{
    public static class ThemeHelper
    {
        // Цветовая палитра
        public static Color PrimaryColor = Color.FromArgb(0, 160, 138);      // #00A08A
        public static Color DarkColor = Color.FromArgb(30, 120, 108);       // #1E786C
        public static Color DeepColor = Color.FromArgb(0, 104, 90);         // #00685A
        public static Color AccentLight = Color.FromArgb(52, 208, 186);     // #34D0BA
        public static Color SoftColor = Color.FromArgb(93, 208, 192);       // #5DD0C0
        public static Color BackgroundLight = Color.FromArgb(245, 247, 250);
        public static Color BorderColor = AccentLight;

        // ============================= ФОРМЫ =============================
        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = BackgroundLight;
        }

        // ============================= КНОПКИ =============================
        public static void StyleGunaButton(Guna2Button btn, bool isPrimary = true)
        {
            btn.BorderRadius = 15;
            btn.BorderThickness = 1;
            btn.Animated = true;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            btn.ForeColor = Color.White;

            if (isPrimary)
            {
                btn.FillColor = DeepColor;
                btn.BorderColor = AccentLight;
                btn.HoverState.FillColor = PrimaryColor;
                btn.HoverState.BorderColor = SoftColor;
            }
            else
            {
                btn.FillColor = DarkColor;
                btn.BorderColor = SoftColor;
                btn.HoverState.FillColor = PrimaryColor;
                btn.HoverState.BorderColor = AccentLight;
            }
        }

        // ============================= МЕТКИ (Guna2HtmlLabel) =============================
        public static void StyleGunaLabel(Guna2HtmlLabel lbl, bool isTitle = false)
        {
            lbl.ForeColor = DeepColor;
            if (isTitle)
                lbl.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            else
                lbl.Font = new Font("Segoe UI", 10);
        }
        public static void StyleGunaLabel(Guna2HtmlLabel lbl, string text)
        {
            lbl.ForeColor = DeepColor;
            lbl.Font = new Font("Segoe UI", 10);
            lbl.Text = text;
        }
        // В ThemeHelper.cs добавить:
        public static void StyleGunaDateTimePicker(Guna.UI2.WinForms.Guna2DateTimePicker dtp)
        {
            dtp.BorderRadius = 10;
            dtp.BorderThickness = 1;
            dtp.BorderColor = AccentLight;
            dtp.FillColor = Color.White;
            dtp.ForeColor = Color.Black;
            dtp.Font = new Font("Segoe UI", 10);
            dtp.CustomFormat = "dd.MM.yyyy";
            dtp.Format = DateTimePickerFormat.Custom;
        }

        // ============================= ТЕКСТОВЫЕ ПОЛЯ (Guna2TextBox) =============================
        public static void StyleGunaTextBox(Guna.UI2.WinForms.Guna2TextBox txt, string placeholder = "", bool multiline = false)
        {
            txt.BorderRadius = 10;
            txt.BorderThickness = 1;
            txt.BorderColor = AccentLight;
            txt.FocusedState.BorderColor = PrimaryColor;
            txt.FillColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.Font = new Font("Segoe UI", 10);
            txt.PlaceholderText = placeholder;
            txt.PlaceholderForeColor = SoftColor;
            if (multiline)
            {
                txt.Multiline = true;
                txt.Height = 60;
            }
        }


        // ============================= ВЫПАДАЮЩИЕ СПИСКИ (Guna2ComboBox) =============================
        public static void StyleGunaComboBox(Guna2ComboBox cmb)
        {
            cmb.BorderRadius = 10;
            cmb.BorderThickness = 1;
            cmb.BorderColor = AccentLight;
            cmb.FocusedState.BorderColor = PrimaryColor;
            cmb.FillColor = Color.White;
            cmb.ForeColor = Color.Black;
            cmb.Font = new Font("Segoe UI", 9);
            cmb.ItemHeight = 25;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // ============================= ТАБЛИЦЫ (Guna2DataGridView) =============================
        public static void StyleGunaDataGridView(Guna2DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = SoftColor;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = DeepColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = AccentLight;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BackgroundLight;
            dgv.RowTemplate.Height = 30;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ============================= ПАНЕЛИ (Guna2Panel) =============================
        public static void StyleGunaPanel(Guna2Panel panel, bool withShadow = true)
        {
            panel.FillColor = Color.White;
            panel.BorderColor = BorderColor;
            panel.BorderThickness = 1;
            panel.BorderRadius = 12;
            if (withShadow)
            {
                panel.ShadowDecoration.Enabled = true;
                panel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);
                panel.ShadowDecoration.Color = Color.FromArgb(50, 0, 0, 0);
            }
        }

        // ============================= СТАНДАРТНЫЕ КОНТРОЛЫ (для совместимости) =============================
        public static void StyleLabel(Label lbl, bool isTitle = false)
        {
            lbl.ForeColor = DeepColor;
            if (isTitle)
                lbl.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            else
                lbl.Font = new Font("Segoe UI", 10);
        }

        public static void StyleButton(Button btn, bool isPrimary = true)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            btn.ForeColor = Color.White;
            if (isPrimary)
            {
                btn.BackColor = DeepColor;
                btn.FlatAppearance.BorderColor = AccentLight;
            }
            else
            {
                btn.BackColor = DarkColor;
                btn.FlatAppearance.BorderColor = SoftColor;
            }
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 10);
        }
        public static void StyleGunaCheckBox(Guna.UI2.WinForms.Guna2CheckBox chk)
        {
            chk.Font = new Font("Segoe UI", 10);
            chk.ForeColor = DeepColor;
            chk.CheckedState.FillColor = PrimaryColor;
            chk.CheckedState.BorderColor = PrimaryColor;
            chk.UncheckedState.BorderColor = AccentLight;
            chk.UncheckedState.FillColor = Color.White;
            chk.AutoSize = false;          // чтобы можно было задать размер
            chk.Size = new Size(120, 30);  // чуть крупнее
        }

        public static void StyleGunaNumericUpDown(Guna.UI2.WinForms.Guna2NumericUpDown num)
        {
            num.BorderRadius = 10;
            num.BorderColor = AccentLight;
            num.FillColor = Color.White;
            num.ForeColor = Color.Black;
            num.Font = new Font("Segoe UI", 10);
            num.BorderThickness = 1;
            num.FocusedState.BorderColor = PrimaryColor;
            num.BackColor = Color.Transparent;
            num.UpDownButtonFillColor = SoftColor;
            num.UpDownButtonForeColor = DeepColor;
        }
      

        public static void StyleChart(Chart chart)
        {
            chart.BackColor = Color.White;
            chart.BorderlineColor = AccentLight;
            chart.BorderlineWidth = 1;
            chart.ChartAreas[0].BackColor = Color.White;
            chart.ChartAreas[0].BorderColor = SoftColor;
            chart.ChartAreas[0].BorderWidth = 1;
            chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 8);
            chart.ChartAreas[0].AxisX.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
            chart.ChartAreas[0].AxisY.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
            chart.ChartAreas[0].AxisX.TitleForeColor = DeepColor;
            chart.ChartAreas[0].AxisY.TitleForeColor = DeepColor;
            foreach (var series in chart.Series)
            {
                series.Color = PrimaryColor;
                series.BorderColor = DarkColor;
                series.Font = new Font("Segoe UI", 8);
            }
        }
    }
}