namespace ConsoleApp3
{
    partial class RoomEditForm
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
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblRoomNumber = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtRoomNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblBuilding = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbBuilding = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRoomType = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbRoomType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFloor = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.numFloor = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.chkAvailable = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lblPrice = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.lblRoomNumber, 0, 1);
            this.tableLayoutPanel.Controls.Add(this.txtRoomNumber, 1, 1);
            this.tableLayoutPanel.Controls.Add(this.lblBuilding, 0, 2);
            this.tableLayoutPanel.Controls.Add(this.cmbBuilding, 1, 2);
            this.tableLayoutPanel.Controls.Add(this.lblRoomType, 0, 3);
            this.tableLayoutPanel.Controls.Add(this.cmbRoomType, 1, 3);
            this.tableLayoutPanel.Controls.Add(this.lblFloor, 0, 4);
            this.tableLayoutPanel.Controls.Add(this.numFloor, 1, 4);
            this.tableLayoutPanel.Controls.Add(this.lblStatus, 0, 5);
            this.tableLayoutPanel.Controls.Add(this.chkAvailable, 1, 5);
            this.tableLayoutPanel.Controls.Add(this.lblPrice, 0, 6);
            this.tableLayoutPanel.Controls.Add(this.txtPrice, 1, 6);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(15, 16);
            this.tableLayoutPanel.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.Padding = new System.Windows.Forms.Padding(8);
            this.tableLayoutPanel.RowCount = 8;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 41F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(420, 325);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel.SetColumnSpan(this.lblTitle, 2);
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Добавление номера";
            this.lblTitle.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRoomNumber
            // 
            this.lblRoomNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoomNumber.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRoomNumber.Location = new System.Drawing.Point(10, 42);
            this.lblRoomNumber.Margin = new System.Windows.Forms.Padding(2);
            this.lblRoomNumber.Name = "lblRoomNumber";
            this.lblRoomNumber.Size = new System.Drawing.Size(117, 37);
            this.lblRoomNumber.TabIndex = 1;
            this.lblRoomNumber.Text = "Номер комнаты:";
            this.lblRoomNumber.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRoomNumber
            // 
            this.txtRoomNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRoomNumber.DefaultText = "";
            this.txtRoomNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRoomNumber.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRoomNumber.Location = new System.Drawing.Point(131, 42);
            this.txtRoomNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txtRoomNumber.Name = "txtRoomNumber";
            this.txtRoomNumber.PlaceholderText = "Введите номер";
            this.txtRoomNumber.SelectedText = "";
            this.txtRoomNumber.Size = new System.Drawing.Size(279, 37);
            this.txtRoomNumber.TabIndex = 2;
            // 
            // lblBuilding
            // 
            this.lblBuilding.BackColor = System.Drawing.Color.Transparent;
            this.lblBuilding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBuilding.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBuilding.Location = new System.Drawing.Point(10, 83);
            this.lblBuilding.Margin = new System.Windows.Forms.Padding(2);
            this.lblBuilding.Name = "lblBuilding";
            this.lblBuilding.Size = new System.Drawing.Size(117, 37);
            this.lblBuilding.TabIndex = 3;
            this.lblBuilding.Text = "Корпус:";
            this.lblBuilding.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbBuilding
            // 
            this.cmbBuilding.BackColor = System.Drawing.Color.Transparent;
            this.cmbBuilding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbBuilding.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbBuilding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuilding.FocusedColor = System.Drawing.Color.Empty;
            this.cmbBuilding.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBuilding.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbBuilding.ItemHeight = 30;
            this.cmbBuilding.Location = new System.Drawing.Point(131, 83);
            this.cmbBuilding.Margin = new System.Windows.Forms.Padding(2);
            this.cmbBuilding.Name = "cmbBuilding";
            this.cmbBuilding.Size = new System.Drawing.Size(279, 36);
            this.cmbBuilding.TabIndex = 4;
            // 
            // lblRoomType
            // 
            this.lblRoomType.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoomType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRoomType.Location = new System.Drawing.Point(10, 124);
            this.lblRoomType.Margin = new System.Windows.Forms.Padding(2);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(117, 37);
            this.lblRoomType.TabIndex = 5;
            this.lblRoomType.Text = "Тип номера:";
            this.lblRoomType.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.BackColor = System.Drawing.Color.Transparent;
            this.cmbRoomType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRoomType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomType.FocusedColor = System.Drawing.Color.Empty;
            this.cmbRoomType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRoomType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbRoomType.ItemHeight = 30;
            this.cmbRoomType.Location = new System.Drawing.Point(131, 124);
            this.cmbRoomType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(279, 36);
            this.cmbRoomType.TabIndex = 6;
            this.cmbRoomType.SelectedIndexChanged += new System.EventHandler(this.cmbRoomType_SelectedIndexChanged);
            // 
            // lblFloor
            // 
            this.lblFloor.BackColor = System.Drawing.Color.Transparent;
            this.lblFloor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFloor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFloor.Location = new System.Drawing.Point(10, 165);
            this.lblFloor.Margin = new System.Windows.Forms.Padding(2);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(117, 37);
            this.lblFloor.TabIndex = 7;
            this.lblFloor.Text = "Этаж:";
            this.lblFloor.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numFloor
            // 
            this.numFloor.BackColor = System.Drawing.Color.Transparent;
            this.numFloor.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numFloor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numFloor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numFloor.Location = new System.Drawing.Point(131, 165);
            this.numFloor.Margin = new System.Windows.Forms.Padding(2);
            this.numFloor.Name = "numFloor";
            this.numFloor.Size = new System.Drawing.Size(279, 37);
            this.numFloor.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(10, 206);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(117, 37);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Статус:";
            this.lblStatus.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkAvailable
            // 
            this.chkAvailable.CheckedState.BorderRadius = 0;
            this.chkAvailable.CheckedState.BorderThickness = 0;
            this.chkAvailable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAvailable.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAvailable.Location = new System.Drawing.Point(131, 206);
            this.chkAvailable.Margin = new System.Windows.Forms.Padding(2);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.Size = new System.Drawing.Size(279, 37);
            this.chkAvailable.TabIndex = 10;
            this.chkAvailable.Text = "Свободен";
            this.chkAvailable.UncheckedState.BorderRadius = 0;
            this.chkAvailable.UncheckedState.BorderThickness = 0;
            // 
            // lblPrice
            // 
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrice.Location = new System.Drawing.Point(10, 247);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(117, 37);
            this.lblPrice.TabIndex = 11;
            this.lblPrice.Text = "Базовая цена:";
            this.lblPrice.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPrice
            // 
            this.txtPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrice.DefaultText = "";
            this.txtPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPrice.Location = new System.Drawing.Point(131, 247);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.PlaceholderText = "Цена за ночь";
            this.txtPrice.SelectedText = "";
            this.txtPrice.Size = new System.Drawing.Size(279, 37);
            this.txtPrice.TabIndex = 12;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelButtons.Location = new System.Drawing.Point(15, 341);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(8);
            this.panelButtons.Size = new System.Drawing.Size(420, 49);
            this.panelButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(290, 10);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(112, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(174, 10);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 32);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // RoomEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 406);
            this.Controls.Add(this.tableLayoutPanel);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RoomEditForm";
            this.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование номера";
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFloor)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRoomNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtRoomNumber;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBuilding;
        private Guna.UI2.WinForms.Guna2ComboBox cmbBuilding;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRoomType;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRoomType;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFloor;
        private Guna.UI2.WinForms.Guna2NumericUpDown numFloor;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStatus;
        private Guna.UI2.WinForms.Guna2CheckBox chkAvailable;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPrice;
        private Guna.UI2.WinForms.Guna2TextBox txtPrice;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}