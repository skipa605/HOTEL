namespace ConsoleApp3
{
    partial class EditBookingForm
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
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblRoom = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbRoom = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPartner = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbPartner = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblCheckIn = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtpCheckIn = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblCheckOut = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtpCheckOut = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblCost = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtCost = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNotes = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtNotes = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStatus = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.tableLayout.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayout.Controls.Add(this.lblRoom, 0, 0);
            this.tableLayout.Controls.Add(this.cmbRoom, 1, 0);
            this.tableLayout.Controls.Add(this.lblPartner, 0, 1);
            this.tableLayout.Controls.Add(this.cmbPartner, 1, 1);
            this.tableLayout.Controls.Add(this.lblCheckIn, 0, 2);
            this.tableLayout.Controls.Add(this.dtpCheckIn, 1, 2);
            this.tableLayout.Controls.Add(this.lblCheckOut, 0, 3);
            this.tableLayout.Controls.Add(this.dtpCheckOut, 1, 3);
            this.tableLayout.Controls.Add(this.lblCost, 0, 4);
            this.tableLayout.Controls.Add(this.txtCost, 1, 4);
            this.tableLayout.Controls.Add(this.lblNotes, 0, 5);
            this.tableLayout.Controls.Add(this.txtNotes, 1, 5);
            this.tableLayout.Controls.Add(this.lblStatus, 0, 6);
            this.tableLayout.Controls.Add(this.cmbStatus, 1, 6);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.Location = new System.Drawing.Point(10, 10);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayout.RowCount = 7;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayout.Size = new System.Drawing.Size(560, 400);
            this.tableLayout.TabIndex = 0;
            // 
            // lblRoom
            // 
            this.lblRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoom.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbRoom
            // 
            this.cmbRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRoom.SelectedIndexChanged += new System.EventHandler(this.cmbRoom_SelectedIndexChanged);
            // 
            // lblPartner
            // 
            this.lblPartner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPartner.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPartner
            // 
            this.cmbPartner.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCheckIn.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Checked = true;
            this.dtpCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCheckOut.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Checked = true;
            this.dtpCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // 
            // lblCost
            // 
            this.lblCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCost.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCost
            // 
            this.txtCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCost.PlaceholderText = "Сумма";
            // 
            // lblNotes
            // 
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotes.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.PlaceholderText = "Примечания";
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Text = "Статус:";
            this.lblStatus.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelButtons.Location = new System.Drawing.Point(10, 410);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelButtons.Size = new System.Drawing.Size(560, 60);
            this.panelButtons.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Size = new System.Drawing.Size(150, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.Size = new System.Drawing.Size(150, 40);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EditBookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 480);
            this.Controls.Add(this.tableLayout);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditBookingForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование бронирования";
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRoom;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRoom;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPartner;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPartner;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCheckIn;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCheckIn;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCheckOut;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCheckOut;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCost;
        private Guna.UI2.WinForms.Guna2TextBox txtCost;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNotes;
        private Guna.UI2.WinForms.Guna2TextBox txtNotes;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblStatus;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}