using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Forms.Common;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling
{
    public partial class Login : Form
    {
        private readonly AuthService _authService = new();

        public Login()
        {
            InitializeComponent();
            ApplyThreeColorTheme();
            WireEvents();
        }

        private void ApplyThreeColorTheme()
        {
            // Strict 3-color theme: Background White, Text Black, Header & Buttons Blue
            BackColor = UiTheme.BackgroundColor;
            panelLeft.BackColor = UiTheme.PrimaryBlue;

            panelAccent.BackColor = UiTheme.BackgroundColor;
            panelAccent.Location = new Point(38, 56);
            panelAccent.Size = new Size(56, 4);

            lblBrand.UseMnemonic = false;
            lblBrand.ForeColor = UiTheme.HeaderTextColor;
            lblBrand.BackColor = UiTheme.PrimaryBlue;
            lblBrand.Location = new Point(34, 76);

            lblTagline.UseMnemonic = false;
            lblTagline.ForeColor = UiTheme.HeaderTextColor;
            lblTagline.BackColor = UiTheme.PrimaryBlue;
            lblTagline.Location = new Point(38, 184);

            panelRight.BackColor = UiTheme.BackgroundColor;
            lblTitle.ForeColor = UiTheme.TextColor;
            lblSubtitle.ForeColor = UiTheme.TextColor;
            lblEmail.ForeColor = UiTheme.TextColor;
            lblPassword.ForeColor = UiTheme.TextColor;

            txtEmail.BackColor = UiTheme.BackgroundColor;
            txtEmail.ForeColor = UiTheme.TextColor;
            txtPassword.BackColor = UiTheme.BackgroundColor;
            txtPassword.ForeColor = UiTheme.TextColor;

            panelEmailLine.BackColor = UiTheme.PrimaryBlue;
            panelPasswordLine.BackColor = UiTheme.PrimaryBlue;

            UiTheme.StyleButton(btnLogin);

            // Secondary action: White background, Blue border, Black text
            btnClear.BackColor = UiTheme.BackgroundColor;
            btnClear.ForeColor = UiTheme.TextColor;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderColor = UiTheme.PrimaryBlue;
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.MouseOverBackColor = UiTheme.BackgroundColor;

            lnkTestDb.LinkColor = UiTheme.PrimaryBlue;
            lnkTestDb.ActiveLinkColor = UiTheme.PrimaryBlueDark;
            lnkTestDb.Location = new Point(60, 464);
        }

        private void WireEvents()
        {
            btnLogin.Click += btnLogin_Click;
            btnClear.Click += btnClear_Click;
            AcceptButton = btnLogin;

            var lnkRegister = new LinkLabel
            {
                Text = "New Customer? Register Here",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                LinkColor = UiTheme.PrimaryBlue,
                ActiveLinkColor = UiTheme.PrimaryBlueDark,
                Location = new Point(305, 464)
            };
            lnkRegister.LinkClicked += (_, _) =>
            {
                using var reg = new RegisterForm();
                reg.ShowDialog(this);
            };
            panelRight.Controls.Add(lnkRegister);

            var panelDemoDivider = new Panel
            {
                BackColor = UiTheme.BackgroundColor,
                Location = new Point(38, 286),
                Size = new Size(260, 1)
            };
            panelLeft.Controls.Add(panelDemoDivider);

            var lblDemoTitle = new Label
            {
                Text = "DEMO ACCOUNTS",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UiTheme.HeaderTextColor,
                BackColor = UiTheme.PrimaryBlue,
                Location = new Point(38, 302)
            };
            panelLeft.Controls.Add(lblDemoTitle);

            var lblDemo = new Label
            {
                Text =
                    "SuperAdmin:\r\n  ceo@autohub.com  |  Admin@123\r\n\r\n" +
                    "Franchise Admin:\r\n  karim@autohub.com  |  Admin@123\r\n  salam@autohub.com  |  Admin@123\r\n\r\n" +
                    "Customer:\r\n  nusrat@mail.com  |  Customer@123",
                AutoSize = true,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = UiTheme.HeaderTextColor,
                BackColor = UiTheme.PrimaryBlue,
                Location = new Point(38, 326)
            };
            panelLeft.Controls.Add(lblDemo);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_authService.Login(txtEmail.Text, txtPassword.Text, out string message))
                {
                    txtPassword.Clear();
                    Hide();
                    using var main = new MainContainer();
                    main.ShowDialog(this);
                    Session.Clear();
                    Show();
                }
                else
                {
                    MessageBox.Show(message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtEmail.Clear();
            txtPassword.Clear();
            txtEmail.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void lnkTestDb_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var testForm = new DatabaseTestForm();
            testForm.ShowDialog(this);
        }
    }
}
