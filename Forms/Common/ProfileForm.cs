using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class ProfileForm : Form
    {
        private readonly AuthService _authService = new();
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private TextBox txtCurrentPwd = null!;
        private TextBox txtNewPwd = null!;

        public ProfileForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            Text = "My Profile & Password";
            ClientSize = new Size(490, 640);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(24, 12, 24, 12), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Profile & Change Password",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var accentStripe = new Panel { Dock = DockStyle.Top, Height = 3, Tag = "accent" };

            var body = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(24, 18, 24, 14)
            };

            var user = Session.CurrentUser!;
            var infoCard = new Panel { Size = new Size(432, 44), Padding = new Padding(12, 10, 12, 10), Margin = new Padding(0, 0, 0, 14), Tag = "white" };
            infoCard.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Account: {user.Email}   |   Role: {user.Role}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            txtName = new TextBox { Text = user.FullName };
            txtPhone = new TextBox { Text = user.Phone ?? string.Empty };
            var btnSaveProfile = new Button { Name = "btnSaveProfile", Tag = "primary", Text = "Save Profile", Size = new Size(165, 38), Margin = new Padding(0, 2, 0, 18) };

            var divider = new Panel { Size = new Size(432, 1), Margin = new Padding(0, 0, 0, 14), Tag = "divider-accent" };

            txtCurrentPwd = new TextBox { UseSystemPasswordChar = true };
            txtNewPwd = new TextBox { UseSystemPasswordChar = true };
            var btnChangePwd = new Button { Name = "btnChangePwd", Tag = "primary", Text = "Change Password", Size = new Size(185, 38), Margin = new Padding(0, 2, 0, 0) };

            btnSaveProfile.Click += (_, _) =>
            {
                bool ok = _authService.UpdateProfile(txtName.Text, txtPhone.Text, out string msg);
                MessageBox.Show(msg, ok ? "Success" : "Validation", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };

            btnChangePwd.Click += (_, _) =>
            {
                bool ok = _authService.ChangePassword(txtCurrentPwd.Text, txtNewPwd.Text, out string msg);
                MessageBox.Show(msg, ok ? "Success" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok)
                {
                    txtCurrentPwd.Clear();
                    txtNewPwd.Clear();
                }
            };

            body.Controls.Add(infoCard);
            body.Controls.Add(Theme.CreateFieldBlock("Full Name", txtName, 432, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 432, "bg"));
            body.Controls.Add(btnSaveProfile);
            body.Controls.Add(divider);
            body.Controls.Add(Theme.CreateFieldBlock("Current Password", txtCurrentPwd, 432, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("New Password", txtNewPwd, 432, "bg"));
            body.Controls.Add(btnChangePwd);

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(24, 12, 24, 12), Tag = "white" };
            var btnClose = new Button { Text = "Close", Dock = DockStyle.Right, Width = 120 };
            btnClose.Click += (_, _) => Close();
            bottomBar.Controls.Add(btnClose);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
        }
    }
}
