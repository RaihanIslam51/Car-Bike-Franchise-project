namespace Car___Bike_Reselling
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelLeft = new Panel();
            lblTagline = new Label();
            lblBrand = new Label();
            panelAccent = new Panel();
            panelRight = new Panel();
            btnClear = new Button();
            lnkTestDb = new LinkLabel();
            btnLogin = new Button();
            panelPasswordLine = new Panel();
            txtPassword = new TextBox();
            lblPassword = new Label();
            panelEmailLine = new Panel();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(15, 23, 42);
            panelLeft.Controls.Add(lblTagline);
            panelLeft.Controls.Add(lblBrand);
            panelLeft.Controls.Add(panelAccent);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(340, 520);
            panelLeft.TabIndex = 0;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            lblTagline.ForeColor = Color.FromArgb(148, 163, 184);
            lblTagline.Location = new Point(40, 285);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(235, 40);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Buy and sell your cars & bikes" + "\r\n" + "safely, quickly and easily.";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(34, 175);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(204, 94);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Car & Bike" + "\r\n" + "Reselling";
            // 
            // panelAccent
            // 
            panelAccent.BackColor = Color.FromArgb(249, 115, 22);
            panelAccent.Location = new Point(40, 150);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(60, 5);
            panelAccent.TabIndex = 0;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(lnkTestDb);
            panelRight.Controls.Add(btnClear);
            panelRight.Controls.Add(btnLogin);
            panelRight.Controls.Add(panelPasswordLine);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(panelEmailLine);
            panelRight.Controls.Add(txtEmail);
            panelRight.Controls.Add(lblEmail);
            panelRight.Controls.Add(lblSubtitle);
            panelRight.Controls.Add(lblTitle);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(340, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(560, 520);
            panelRight.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnClear.ForeColor = Color.FromArgb(71, 85, 105);
            btnClear.Location = new Point(60, 400);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(440, 44);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            //btnClear.Click += btnClear_Click;
            // 
            // lnkTestDb
            // 
            lnkTestDb.AutoSize = true;
            lnkTestDb.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lnkTestDb.LinkColor = Color.FromArgb(249, 115, 22);
            lnkTestDb.ActiveLinkColor = Color.FromArgb(194, 65, 12);
            lnkTestDb.Location = new Point(60, 462);
            lnkTestDb.Name = "lnkTestDb";
            lnkTestDb.Size = new Size(165, 17);
            lnkTestDb.TabIndex = 10;
            lnkTestDb.TabStop = true;
            lnkTestDb.Text = "Test Database Connection";
            lnkTestDb.LinkClicked += lnkTestDb_LinkClicked;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(249, 115, 22);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(194, 65, 12);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 88, 12);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(60, 335);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(440, 50);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            //btnLogin.Click += btnLogin_Click;
            // 
            // panelPasswordLine
            // 
            panelPasswordLine.BackColor = Color.FromArgb(203, 213, 225);
            panelPasswordLine.Location = new Point(60, 290);
            panelPasswordLine.Name = "panelPasswordLine";
            panelPasswordLine.Size = new Size(440, 2);
            panelPasswordLine.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(60, 260);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(440, 22);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblPassword.Location = new Point(60, 234);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(70, 17);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "PASSWORD";
            // 
            // panelEmailLine
            // 
            panelEmailLine.BackColor = Color.FromArgb(203, 213, 225);
            panelEmailLine.Location = new Point(60, 210);
            panelEmailLine.Name = "panelEmailLine";
            panelEmailLine.Size = new Size(440, 2);
            panelEmailLine.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(60, 180);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(440, 22);
            txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(60, 154);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 17);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "EMAIL";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(62, 98);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(255, 19);
            lblSubtitle.TabIndex = 5;
            lblSubtitle.Text = "Please login to continue to your account";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(54, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(185, 45);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Welcome Back";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 520);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Car & Bike Reselling";
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private Panel panelAccent;
        private Label lblBrand;
        private Label lblTagline;
        private Panel panelRight;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Panel panelEmailLine;
        private Label lblPassword;
        private TextBox txtPassword;
        private Panel panelPasswordLine;
        private Button btnLogin;
        private Button btnClear;
        private LinkLabel lnkTestDb;
    }
}