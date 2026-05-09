namespace ConsoleApp3
{
    partial class otchetForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblUserInfo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tableLayoutTop = new System.Windows.Forms.TableLayoutPanel();
            this.flowFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbReportType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpStartDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpEndDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerate = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportCsv = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportHtml = new Guna.UI2.WinForms.Guna2Button();
            this.btnPrint = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.dataGridViewReports = new Guna.UI2.WinForms.Guna2DataGridView();
            this.chartReport = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSummary = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.tableLayoutMain.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.tableLayoutTop.SuspendLayout();
            this.flowFilters.SuspendLayout();
            this.flowButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartReport)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutMain
            // 
            this.tableLayoutMain.ColumnCount = 1;
            this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutMain.Controls.Add(this.panelTop, 0, 0);
            this.tableLayoutMain.Controls.Add(this.splitContainer, 0, 1);
            this.tableLayoutMain.Controls.Add(this.lblSummary, 0, 2);
            this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutMain.Name = "tableLayoutMain";
            this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutMain.RowCount = 3;
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayoutMain.Size = new System.Drawing.Size(1100, 700);
            this.tableLayoutMain.TabIndex = 0;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblUserInfo);
            this.panelTop.Controls.Add(this.tableLayoutTop);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(1080, 150);
            this.panelTop.TabIndex = 0;
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblUserInfo.Location = new System.Drawing.Point(15, 10);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(300, 17);
            this.lblUserInfo.TabIndex = 0;
            this.lblUserInfo.Text = "Пользователь";
            // 
            // tableLayoutTop
            // 
            this.tableLayoutTop.ColumnCount = 1;
            this.tableLayoutTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutTop.Controls.Add(this.flowFilters, 0, 0);
            this.tableLayoutTop.Controls.Add(this.flowButtons, 0, 1);
            this.tableLayoutTop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutTop.Location = new System.Drawing.Point(10, 30);
            this.tableLayoutTop.Name = "tableLayoutTop";
            this.tableLayoutTop.RowCount = 2;
            this.tableLayoutTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayoutTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tableLayoutTop.Size = new System.Drawing.Size(1060, 90);
            this.tableLayoutTop.TabIndex = 1;
            // 
            // flowFilters
            // 
            this.flowFilters.Controls.Add(this.cmbReportType);
            this.flowFilters.Controls.Add(this.dtpStartDate);
            this.flowFilters.Controls.Add(this.dtpEndDate);
            this.flowFilters.Location = new System.Drawing.Point(3, 3);
            this.flowFilters.Name = "flowFilters";
            this.flowFilters.Size = new System.Drawing.Size(1054, 45);
            this.flowFilters.TabIndex = 0;
            // 
            // cmbReportType
            // 
            this.cmbReportType.Size = new System.Drawing.Size(200, 40);
            this.cmbReportType.TabIndex = 0;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Size = new System.Drawing.Size(140, 40);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Size = new System.Drawing.Size(140, 40);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // flowButtons
            // 
            this.flowButtons.Controls.Add(this.btnGenerate);
            this.flowButtons.Controls.Add(this.btnExportCsv);
            this.flowButtons.Controls.Add(this.btnExportHtml);
            this.flowButtons.Controls.Add(this.btnPrint);
            this.flowButtons.Controls.Add(this.btnClose);
            this.flowButtons.Location = new System.Drawing.Point(3, 48);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(1054, 45);
            this.flowButtons.TabIndex = 1;
            this.flowButtons.WrapContents = false;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Size = new System.Drawing.Size(200, 40);
            this.btnGenerate.TabIndex = 0;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Size = new System.Drawing.Size(200, 40);
            // 
            // btnExportHtml
            // 
            this.btnExportHtml.Size = new System.Drawing.Size(200, 40);
            // 
            // btnPrint
            // 
            this.btnPrint.Size = new System.Drawing.Size(200, 40);
            // 
            // btnClose
            // 
            this.btnClose.Size = new System.Drawing.Size(200, 40);
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(13, 153);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Vertical;
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.dataGridViewReports);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.chartReport);
            this.splitContainer.Size = new System.Drawing.Size(1074, 470);
            this.splitContainer.SplitterDistance = 550;
            this.splitContainer.TabIndex = 1;
            // 
            // dataGridViewReports
            // 
            this.dataGridViewReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewReports.ReadOnly = true;
            this.dataGridViewReports.RowHeadersVisible = false;
            this.dataGridViewReports.Size = new System.Drawing.Size(550, 470);
            this.dataGridViewReports.TabIndex = 0;
            // 
            // chartReport
            // 
            this.chartReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartReport.Location = new System.Drawing.Point(0, 0);
            this.chartReport.Size = new System.Drawing.Size(519, 470);
            this.chartReport.TabIndex = 0;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = false;
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSummary.Location = new System.Drawing.Point(13, 626);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(1074, 50);
            this.lblSummary.TabIndex = 2;
            this.lblSummary.Text = "Сводка";
            this.lblSummary.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // otchetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tableLayoutMain);
            this.Name = "otchetForm";
            this.Text = "Отчёты";
            this.tableLayoutMain.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.tableLayoutTop.ResumeLayout(false);
            this.flowFilters.ResumeLayout(false);
            this.flowButtons.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartReport)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
        private System.Windows.Forms.Panel panelTop;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblUserInfo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutTop;
        private System.Windows.Forms.FlowLayoutPanel flowFilters;
        private Guna.UI2.WinForms.Guna2ComboBox cmbReportType;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpStartDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpEndDate;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private Guna.UI2.WinForms.Guna2Button btnGenerate;
        private Guna.UI2.WinForms.Guna2Button btnExportCsv;
        private Guna.UI2.WinForms.Guna2Button btnExportHtml;
        private Guna.UI2.WinForms.Guna2Button btnPrint;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.SplitContainer splitContainer;
        private Guna.UI2.WinForms.Guna2DataGridView dataGridViewReports;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartReport;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSummary;
    }
}