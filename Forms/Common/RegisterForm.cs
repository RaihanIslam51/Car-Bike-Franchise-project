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
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            Text = "Customer Registration";
            ClientSize = new Size(460, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(24, 12, 24, 12), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Create Customer Account",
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

            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };
            txtConfirm = new TextBox { UseSystemPasswordChar = true };

            body.Controls.Add(Theme.CreateFieldBlock("Full Name", txtName, 404, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Email", txtEmail, 404, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 404, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Password (min 6 chars)", txtPassword, 404, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Confirm Password", txtConfirm, 404, "bg"));

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 68, Padding = new Padding(24, 14, 24, 14), Tag = "white" };
            var btnRegister = new Button { Name = "btnRegister", Tag = "primary", Text = "Register", Dock = DockStyle.Left, Width = 175 };
            var btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Right, Width = 130 };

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

            bottomBar.Controls.Add(btnRegister);
            bottomBar.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
            AcceptButton = btnRegister;
        }
    }
}
