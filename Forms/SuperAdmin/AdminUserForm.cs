using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class AdminUserForm : Form
    {
        private readonly AuthService _authService = new();
        private readonly FranchiseService _franchiseService = new();
        private DataGridView dgv = null!;
        private TextBox txtName = null!, txtEmail = null!, txtPhone = null!, txtPassword = null!;
        private ComboBox cmbFranchise = null!;

        public AdminUserForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Manage Franchise Admins";
            Size = new Size(940, 560);

            var lblTitle = new Label { Text = "Franchise Admin Accounts", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };

            txtName = AddInput("Full Name", 16, 50, 180);
            txtEmail = AddInput("Email", 210, 50, 190);
            txtPhone = AddInput("Phone", 414, 50, 130);
            txtPassword = AddInput("Password", 558, 50, 140);
            txtPassword.UseSystemPasswordChar = true;

            Controls.Add(new Label { Text = "Assign Franchise", AutoSize = true, Location = new Point(712, 50) });
            cmbFranchise = new ComboBox { Location = new Point(712, 70), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbFranchise);

            var btnCreate = new Button { Text = "Create Admin", Size = new Size(140, 34), Location = new Point(16, 108) };
            var btnToggle = new Button { Text = "Activate / Deactivate Selected", Size = new Size(210, 34), Location = new Point(170, 108) };

            btnCreate.Click += (_, _) => CreateAdmin();
            btnToggle.Click += (_, _) => ToggleSelected();

            dgv = new DataGridView { Location = new Point(16, 156), Size = new Size(896, 355) };
            Controls.AddRange(new Control[] { lblTitle, btnCreate, btnToggle, dgv });
        }

        private TextBox AddInput(string label, int x, int y, int w)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y) });
            var tb = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 26) };
            Controls.Add(tb);
            return tb;
        }

        private void LoadData()
        {
            cmbFranchise.DataSource = _franchiseService.GetAll(activeOnly: true);
            cmbFranchise.DisplayMember = "Name";
            cmbFranchise.ValueMember = "FranchiseId";
            dgv.DataSource = _authService.GetAllAdmins();
        }

        private void CreateAdmin()
        {
            if (cmbFranchise.SelectedValue == null)
            {
                MessageBox.Show("Please select an active franchise.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int franchiseId = Convert.ToInt32(cmbFranchise.SelectedValue);
            bool ok = _authService.CreateFranchiseAdmin(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text, franchiseId, out string msg);
            MessageBox.Show(msg, ok ? "Success" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok)
            {
                txtName.Clear();
                txtEmail.Clear();
                txtPhone.Clear();
                txtPassword.Clear();
                LoadData();
            }
        }

        private void ToggleSelected()
        {
            if (dgv.CurrentRow == null) return;
            int userId = Convert.ToInt32(dgv.CurrentRow.Cells["UserId"].Value);
            bool active = Convert.ToBoolean(dgv.CurrentRow.Cells["IsActive"].Value);
            _authService.SetAdminActive(userId, !active);
            LoadData();
        }
    }
}
