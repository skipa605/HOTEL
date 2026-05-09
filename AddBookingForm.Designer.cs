namespace ConsoleApp3
{
    partial class AddBookingForm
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
            this.lblClient = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cmbClient = new Guna.UI2.WinForms.Guna2ComboBox();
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
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.tableLayout.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayout
            // 
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayout.Controls.Add(this.lblClient, 0, 0);
            this.tableLayout.Controls.Add(this.cmbClient, 1, 0);
            this.tableLayout.Controls.Add(this.lblRoom, 0, 1);
            this.tableLayout.Controls.Add(this.cmbRoom, 1, 1);
            this.tableLayout.Controls.Add(this.lblPartner, 0, 2);
            this.tableLayout.Controls.Add(this.cmbPartner, 1, 2);
            this.tableLayout.Controls.Add(this.lblCheckIn, 0, 3);
            this.tableLayout.Controls.Add(this.dtpCheckIn, 1, 3);
            this.tableLayout.Controls.Add(this.lblCheckOut, 0, 4);
            this.tableLayout.Controls.Add(this.dtpCheckOut, 1, 4);
            this.tableLayout.Controls.Add(this.lblCost, 0, 5);
            this.tableLayout.Controls.Add(this.txtCost, 1, 5);
            this.tableLayout.Controls.Add(this.lblNotes, 0, 6);
            this.tableLayout.Controls.Add(this.txtNotes, 1, 6);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.Location = new System.Drawing.Point(15, 16);
            this.tableLayout.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.tableLayout.RowCount = 7;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayout.Size = new System.Drawing.Size(420, 366);
            this.tableLayout.TabIndex = 0;
            // 
            // lblClient
            // 
            this.lblClient.BackColor = System.Drawing.Color.Transparent;
            this.lblClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClient.Location = new System.Drawing.Point(13, 14);
            this.lblClient.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(115, 41);
            this.lblClient.TabIndex = 0;
            this.lblClient.Text = null;
            this.lblClient.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbClient
            // 
            this.cmbClient.BackColor = System.Drawing.Color.Transparent;
            this.cmbClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbClient.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FocusedColor = System.Drawing.Color.Empty;
            this.cmbClient.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbClient.ItemHeight = 30;
            this.cmbClient.Location = new System.Drawing.Point(132, 14);
            this.cmbClient.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(275, 36);
            this.cmbClient.TabIndex = 1;
            // 
            // lblRoom
            // 
            this.lblRoom.BackColor = System.Drawing.Color.Transparent;
            this.lblRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoom.Location = new System.Drawing.Point(13, 59);
            this.lblRoom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(115, 41);
            this.lblRoom.TabIndex = 2;
            this.lblRoom.Text = null;
            this.lblRoom.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbRoom
            // 
            this.cmbRoom.BackColor = System.Drawing.Color.Transparent;
            this.cmbRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRoom.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoom.FocusedColor = System.Drawing.Color.Empty;
            this.cmbRoom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbRoom.ItemHeight = 30;
            this.cmbRoom.Location = new System.Drawing.Point(132, 59);
            this.cmbRoom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.Size = new System.Drawing.Size(275, 36);
            this.cmbRoom.TabIndex = 3;
            this.cmbRoom.SelectedIndexChanged += new System.EventHandler(this.cmbRoom_SelectedIndexChanged);
            // 
            // lblPartner
            // 
            this.lblPartner.BackColor = System.Drawing.Color.Transparent;
            this.lblPartner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPartner.Location = new System.Drawing.Point(13, 104);
            this.lblPartner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblPartner.Name = "lblPartner";
            this.lblPartner.Size = new System.Drawing.Size(115, 41);
            this.lblPartner.TabIndex = 4;
            this.lblPartner.Text = null;
            this.lblPartner.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPartner
            // 
            this.cmbPartner.BackColor = System.Drawing.Color.Transparent;
            this.cmbPartner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPartner.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPartner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPartner.FocusedColor = System.Drawing.Color.Empty;
            this.cmbPartner.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPartner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbPartner.ItemHeight = 30;
            this.cmbPartner.Location = new System.Drawing.Point(132, 104);
            this.cmbPartner.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPartner.Name = "cmbPartner";
            this.cmbPartner.Size = new System.Drawing.Size(275, 36);
            this.cmbPartner.TabIndex = 5;
            // 
            // lblCheckIn
            // 
            this.lblCheckIn.BackColor = System.Drawing.Color.Transparent;
            this.lblCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCheckIn.Location = new System.Drawing.Point(13, 149);
            this.lblCheckIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblCheckIn.Name = "lblCheckIn";
            this.lblCheckIn.Size = new System.Drawing.Size(115, 41);
            this.lblCheckIn.TabIndex = 6;
            this.lblCheckIn.Text = null;
            this.lblCheckIn.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.Checked = true;
            this.dtpCheckIn.CustomFormat = "dd.MM.yyyy";
            this.dtpCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckIn.Location = new System.Drawing.Point(132, 149);
            this.dtpCheckIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckIn.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpCheckIn.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(275, 41);
            this.dtpCheckIn.TabIndex = 7;
            this.dtpCheckIn.Value = new System.DateTime(2026, 5, 9, 16, 3, 38, 599);
            // 
            // lblCheckOut
            // 
            this.lblCheckOut.BackColor = System.Drawing.Color.Transparent;
            this.lblCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCheckOut.Location = new System.Drawing.Point(13, 194);
            this.lblCheckOut.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblCheckOut.Name = "lblCheckOut";
            this.lblCheckOut.Size = new System.Drawing.Size(115, 41);
            this.lblCheckOut.TabIndex = 8;
            this.lblCheckOut.Text = null;
            this.lblCheckOut.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.Checked = true;
            this.dtpCheckOut.CustomFormat = "dd.MM.yyyy";
            this.dtpCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCheckOut.Location = new System.Drawing.Point(132, 194);
            this.dtpCheckOut.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpCheckOut.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpCheckOut.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(275, 41);
            this.dtpCheckOut.TabIndex = 9;
            this.dtpCheckOut.Value = new System.DateTime(2026, 5, 9, 16, 3, 38, 630);
            // 
            // lblCost
            // 
            this.lblCost.BackColor = System.Drawing.Color.Transparent;
            this.lblCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCost.Location = new System.Drawing.Point(13, 239);
            this.lblCost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(115, 41);
            this.lblCost.TabIndex = 10;
            this.lblCost.Text = null;
            this.lblCost.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCost
            // 
            this.txtCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCost.DefaultText = "";
            this.txtCost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCost.Location = new System.Drawing.Point(132, 239);
            this.txtCost.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtCost.Name = "txtCost";
            this.txtCost.PlaceholderText = "Сумма в рублях";
            this.txtCost.SelectedText = "";
            this.txtCost.Size = new System.Drawing.Size(275, 41);
            this.txtCost.TabIndex = 11;
            // 
            // lblNotes
            // 
            this.lblNotes.BackColor = System.Drawing.Color.Transparent;
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotes.Location = new System.Drawing.Point(13, 284);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(115, 68);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = null;
            this.lblNotes.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            this.txtNotes.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNotes.DefaultText = "";
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotes.Location = new System.Drawing.Point(132, 284);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.PlaceholderText = "Дополнительная информация";
            this.txtNotes.SelectedText = "";
            this.txtNotes.Size = new System.Drawing.Size(275, 68);
            this.txtNotes.TabIndex = 13;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnAdd);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelButtons.Location = new System.Drawing.Point(15, 382);
            this.panelButtons.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.panelButtons.Size = new System.Drawing.Size(420, 57);
            this.panelButtons.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(284, 14);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 37);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(168, 14);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(112, 37);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Забронировать";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // AddBookingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 455);
            this.Controls.Add(this.tableLayout);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddBookingForm";
            this.Padding = new System.Windows.Forms.Padding(15, 16, 15, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новое бронирование";
            this.tableLayout.ResumeLayout(false);
            this.tableLayout.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblClient;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClient;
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
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
    }
}