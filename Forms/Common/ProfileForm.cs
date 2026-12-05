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
            UiTheme.ApplyToForm(this);
        }

        private void BuildUi()
        {
            Text = "My Profile & Password";
            Size = new Size(460, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 54, Tag = "header" };
            header.Controls.Add(new Label
            {
                Text = "Profile & Change Password",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            var user = Session.CurrentUser!;
            var lblInfo = new Label
            {
                Text = $"Email: {user.Email}   |   Role: {user.Role}",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(24, 68)
            };

            txtName = new TextBox { Text = user.FullName, Location = new Point(24, 118), Size = new Size(390, 26) };
            txtPhone = new TextBox { Text = user.Phone ?? string.Empty, Location = new Point(24, 168), Size = new Size(390, 26) };
            var btnSaveProfile = new Button { Text = "Save Profile", Location = new Point(24, 204), Size = new Size(140, 34) };

            txtCurrentPwd = new TextBox { Location = new Point(24, 274), Size = new Size(390, 26), UseSystemPasswordChar = true };
            txtNewPwd = new TextBox { Location = new Point(24, 324), Size = new Size(390, 26), UseSystemPasswordChar = true };
            var btnChangePwd = new Button { Text = "Change Password", Location = new Point(24, 360), Size = new Size(160, 34) };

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

            Controls.AddRange(new Control[]
            {
                header, lblInfo,
                new Label { Text = "Full Name", AutoSize = true, Location = new Point(24, 98) }, txtName,
                new Label { Text = "Phone", AutoSize = true, Location = new Point(24, 148) }, txtPhone,
                btnSaveProfile,
                new Label { Text = "Current Password", AutoSize = true, Location = new Point(24, 254) }, txtCurrentPwd,
                new Label { Text = "New Password", AutoSize = true, Location = new Point(24, 304) }, txtNewPwd,
                btnChangePwd
            });
        }
    }
}
