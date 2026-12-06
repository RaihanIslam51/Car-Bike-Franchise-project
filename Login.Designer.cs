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
            leftStack = new FlowLayoutPanel();
            panelAccent = new Panel();
            lblBrand = new Label();
            lblTagline = new Label();
            panelDemoDivider = new Panel();
            lblDemoTitle = new Label();
            lblDemo = new Label();
            panelRight = new Panel();
            rightStack = new FlowLayoutPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            panelEmailLine = new Panel();
            lblPassword = new Label();
            txtPassword = new TextBox();
            panelPasswordLine = new Panel();
            btnLogin = new Button();
            btnClear = new Button();
            linksPanel = new Panel();
            lnkTestDb = new LinkLabel();
            lnkRegister = new LinkLabel();
            panelLeft.SuspendLayout();
            leftStack.SuspendLayout();
            panelRight.SuspendLayout();
            rightStack.SuspendLayout();
            linksPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(leftStack);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(36, 44, 30, 30);
            panelLeft.Size = new Size(340, 560);
            panelLeft.TabIndex = 0;
            panelLeft.Tag = "primary";
            // 
            // leftStack
            // 
            leftStack.Dock = DockStyle.Fill;
            leftStack.FlowDirection = FlowDirection.TopDown;
            leftStack.Location = new Point(36, 44);
            leftStack.Name = "leftStack";
            leftStack.Size = new Size(274, 486);
            leftStack.TabIndex = 0;
            leftStack.Tag = "primary";
            leftStack.WrapContents = false;
            leftStack.Controls.Add(panelAccent);
            leftStack.Controls.Add(lblBrand);
            leftStack.Controls.Add(lblTagline);
            leftStack.Controls.Add(panelDemoDivider);
            leftStack.Controls.Add(lblDemoTitle);
            leftStack.Controls.Add(lblDemo);
            // 
            // panelAccent
            // 
            panelAccent.Location = new Point(0, 0);
            panelAccent.Margin = new Padding(0, 0, 0, 18);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(56, 4);
            panelAccent.TabIndex = 0;
            panelAccent.Tag = "accent";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            lblBrand.Location = new Point(0, 22);
            lblBrand.Margin = new Padding(0, 0, 0, 10);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(190, 86);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Car & Bike\r\nReselling";
            lblBrand.UseMnemonic = false;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblTagline.Location = new Point(0, 118);
            lblTagline.Margin = new Padding(0, 0, 0, 26);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(240, 38);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Franchise Management System\r\nBuy & sell vehicles safely.";
            lblTagline.UseMnemonic = false;
            // 
            // panelDemoDivider
            // 
            panelDemoDivider.Location = new Point(0, 182);
            panelDemoDivider.Margin = new Padding(0, 0, 0, 16);
            panelDemoDivider.Name = "panelDemoDivider";
            panelDemoDivider.Size = new Size(260, 1);
            panelDemoDivider.TabIndex = 3;
            panelDemoDivider.Tag = "divider-light";
            // 
            // lblDemoTitle
            // 
            lblDemoTitle.AutoSize = true;
            lblDemoTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblDemoTitle.Location = new Point(0, 199);
            lblDemoTitle.Margin = new Padding(0, 0, 0, 8);
            lblDemoTitle.Name = "lblDemoTitle";
            lblDemoTitle.Size = new Size(120, 17);
            lblDemoTitle.TabIndex = 4;
            lblDemoTitle.Text = "DEMO ACCOUNTS";
            lblDemoTitle.UseMnemonic = false;
            // 
            // lblDemo
            // 
            lblDemo.AutoSize = true;
            lblDemo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDemo.Location = new Point(0, 224);
            lblDemo.Margin = new Padding(0);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(260, 160);
            lblDemo.TabIndex = 5;
            lblDemo.Text = "SuperAdmin:\r\n  ceo@autohub.com  |  Admin@123\r\n\r\nFranchise Admin:\r\n  karim@autohub.com  |  Admin@123\r\n  salam@autohub.com  |  Admin@123\r\n\r\nCustomer:\r\n  nusrat@mail.com  |  Customer@123";
            lblDemo.UseMnemonic = false;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(rightStack);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(340, 0);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(58, 42, 58, 30);
            panelRight.Size = new Size(560, 560);
            panelRight.TabIndex = 1;
            panelRight.Tag = "white";
            // 
            // rightStack
            // 
            rightStack.Dock = DockStyle.Fill;
            rightStack.FlowDirection = FlowDirection.TopDown;
            rightStack.Location = new Point(58, 42);
            rightStack.Name = "rightStack";
            rightStack.Size = new Size(444, 488);
            rightStack.TabIndex = 0;
            rightStack.Tag = "white";
            rightStack.WrapContents = false;
            rightStack.Controls.Add(lblTitle);
            rightStack.Controls.Add(lblSubtitle);
            rightStack.Controls.Add(lblEmail);
            rightStack.Controls.Add(txtEmail);
            rightStack.Controls.Add(panelEmailLine);
            rightStack.Controls.Add(lblPassword);
            rightStack.Controls.Add(txtPassword);
            rightStack.Controls.Add(panelPasswordLine);
            rightStack.Controls.Add(btnLogin);
            rightStack.Controls.Add(btnClear);
            rightStack.Controls.Add(linksPanel);
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0, 0, 0, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Welcome Back";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.Location = new Point(0, 44);
            lblSubtitle.Margin = new Padding(0, 0, 0, 30);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(255, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Please login to continue to your account";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblEmail.Location = new Point(0, 93);
            lblEmail.Margin = new Padding(0, 0, 0, 6);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 17);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "EMAIL";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtEmail.Location = new Point(0, 116);
            txtEmail.Margin = new Padding(0, 0, 0, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(440, 26);
            txtEmail.TabIndex = 3;
            txtEmail.Tag = "underline";
            // 
            // panelEmailLine
            // 
            panelEmailLine.Location = new Point(0, 146);
            panelEmailLine.Margin = new Padding(0, 0, 0, 22);
            panelEmailLine.Name = "panelEmailLine";
            panelEmailLine.Size = new Size(440, 2);
            panelEmailLine.TabIndex = 4;
            panelEmailLine.Tag = "divider-accent";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblPassword.Location = new Point(0, 170);
            lblPassword.Margin = new Padding(0, 0, 0, 6);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 17);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "PASSWORD";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtPassword.Location = new Point(0, 193);
            txtPassword.Margin = new Padding(0, 0, 0, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(440, 26);
            txtPassword.TabIndex = 6;
            txtPassword.Tag = "underline";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // panelPasswordLine
            // 
            panelPasswordLine.Location = new Point(0, 223);
            panelPasswordLine.Margin = new Padding(0, 0, 0, 28);
            panelPasswordLine.Name = "panelPasswordLine";
            panelPasswordLine.Size = new Size(440, 2);
            panelPasswordLine.TabIndex = 7;
            panelPasswordLine.Tag = "divider-accent";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(0, 253);
            btnLogin.Margin = new Padding(0, 0, 0, 12);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(440, 46);
            btnLogin.TabIndex = 8;
            btnLogin.Tag = "primary";
            btnLogin.Text = "Login";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(0, 311);
            btnClear.Margin = new Padding(0, 0, 0, 20);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(440, 42);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            // 
            // linksPanel
            // 
            linksPanel.Controls.Add(lnkRegister);
            linksPanel.Controls.Add(lnkTestDb);
            linksPanel.Location = new Point(0, 373);
            linksPanel.Margin = new Padding(0);
            linksPanel.Name = "linksPanel";
            linksPanel.Size = new Size(440, 36);
            linksPanel.TabIndex = 10;
            linksPanel.Tag = "white";
            // 
            // lnkTestDb
            // 
            lnkTestDb.AutoSize = true;
            lnkTestDb.Dock = DockStyle.Left;
            lnkTestDb.Location = new Point(0, 0);
            lnkTestDb.Name = "lnkTestDb";
            lnkTestDb.Size = new Size(165, 30);
            lnkTestDb.TabIndex = 0;
            lnkTestDb.TabStop = true;
            lnkTestDb.Text = "Test Database Connection";
            lnkTestDb.TextAlign = ContentAlignment.MiddleLeft;
            lnkTestDb.LinkClicked += lnkTestDb_LinkClicked;
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Dock = DockStyle.Right;
            lnkRegister.Location = new Point(250, 0);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(190, 30);
            lnkRegister.TabIndex = 1;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "New Customer? Register Here";
            lnkRegister.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 560);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Car & Bike Reselling";
            panelLeft.ResumeLayout(false);
            leftStack.ResumeLayout(false);
            leftStack.PerformLayout();
            panelRight.ResumeLayout(false);
            rightStack.ResumeLayout(false);
            rightStack.PerformLayout();
            linksPanel.ResumeLayout(false);
            linksPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private FlowLayoutPanel leftStack;
        private Panel panelAccent;
        private Label lblBrand;
        private Label lblTagline;
        private Panel panelDemoDivider;
        private Label lblDemoTitle;
        private Label lblDemo;
        private Panel panelRight;
        private FlowLayoutPanel rightStack;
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
        private Panel linksPanel;
        private LinkLabel lnkTestDb;
        private LinkLabel lnkRegister;
    }
}
