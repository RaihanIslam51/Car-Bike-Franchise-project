namespace Car___Bike_Reselling.Forms.Common
{
    partial class DatabaseTestForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTarget = new Label();
            lblStatus = new Label();
            txtDetails = new TextBox();
            btnTestConnection = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(24, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SQL Server Connection Test";
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = false;
            lblTarget.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblTarget.ForeColor = Color.FromArgb(71, 85, 105);
            lblTarget.Location = new Point(24, 54);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(472, 36);
            lblTarget.TabIndex = 1;
            lblTarget.Text = "Server: (loading...)";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(24, 98);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(140, 19);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status: Not tested";
            // 
            // txtDetails
            // 
            txtDetails.BackColor = Color.FromArgb(248, 250, 252);
            txtDetails.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtDetails.ForeColor = Color.FromArgb(15, 23, 42);
            txtDetails.Location = new Point(24, 128);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Vertical;
            txtDetails.Size = new Size(472, 95);
            txtDetails.TabIndex = 3;
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = Color.FromArgb(249, 115, 22);
            btnTestConnection.Cursor = Cursors.Hand;
            btnTestConnection.FlatAppearance.BorderSize = 0;
            btnTestConnection.FlatStyle = FlatStyle.Flat;
            btnTestConnection.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnTestConnection.ForeColor = Color.White;
            btnTestConnection.Location = new Point(24, 240);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(200, 40);
            btnTestConnection.TabIndex = 4;
            btnTestConnection.Text = "Test Connection";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnClose.ForeColor = Color.FromArgb(71, 85, 105);
            btnClose.Location = new Point(376, 240);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // DatabaseTestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(520, 304);
            Controls.Add(btnClose);
            Controls.Add(btnTestConnection);
            Controls.Add(txtDetails);
            Controls.Add(lblStatus);
            Controls.Add(lblTarget);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DatabaseTestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Connection Test";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTarget;
        private Label lblStatus;
        private TextBox txtDetails;
        private Button btnTestConnection;
        private Button btnClose;
    }
}
