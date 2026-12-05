using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class RegisterForm : Form
    {
        private readonly AuthService _authService = new();
        private TextBox txtName = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPhone = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirm = null!;

        public RegisterForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
        }

        private void BuildUi()
        {
            Text = "Customer Registration";
            Size = new Size(440, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 56, Tag = "header" };
            var lblHeader = new Label
            {
                Text = "Create Customer Account",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            header.Controls.Add(lblHeader);

            int y = 76;
            txtName = AddField("Full Name", ref y);
            txtEmail = AddField("Email", ref y);
            txtPhone = AddField("Phone", ref y);
            txtPassword = AddField("Password (min 6 chars)", ref y, isPassword: true);
            txtConfirm = AddField("Confirm Password", ref y, isPassword: true);

            var btnRegister = new Button { Text = "Register", Size = new Size(160, 38), Location = new Point(24, y + 10) };
            var btnCancel = new Button { Text = "Cancel", Size = new Size(120, 38), Location = new Point(276, y + 10) };

            btnRegister.Click += (_, _) =>
            {
                if (txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (_authService.RegisterCustomer(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text, out string msg))
                    {
                        MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancel.Click += (_, _) => Close();
            Controls.AddRange(new Control[] { header, btnRegister, btnCancel });
            AcceptButton = btnRegister;
        }

        private TextBox AddField(string label, ref int y, bool isPassword = false)
        {
            var lbl = new Label { Text = label, AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(24, y) };
            var txt = new TextBox
            {
                Location = new Point(24, y + 22),
                Size = new Size(372, 26),
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = isPassword
            };
            Controls.Add(lbl);
            Controls.Add(txt);
            y += 58;
            return txt;
        }
    }
}
