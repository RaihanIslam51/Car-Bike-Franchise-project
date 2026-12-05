using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class FranchiseForm : Form
    {
        private readonly FranchiseService _service = new();
        private DataGridView dgv = null!;
        private TextBox txtName = null!, txtCity = null!, txtAddress = null!, txtPhone = null!, txtLicense = null!;
        private NumericUpDown numCommission = null!;
        private int _selectedId = 0;

        public FranchiseForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Manage Franchises";
            Size = new Size(960, 580);

            var lblTitle = new Label { Text = "Franchise Management", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };

            int y = 52;
            txtName = AddInput("Franchise Name", 16, y, 220);
            txtCity = AddInput("City", 250, y, 160);
            txtPhone = AddInput("Phone", 424, y, 160);
            txtLicense = AddInput("License No", 598, y, 160);

            Controls.Add(new Label { Text = "Commission %", AutoSize = true, Location = new Point(772, y) });
            numCommission = new NumericUpDown { Location = new Point(772, y + 20), Size = new Size(160, 26), DecimalPlaces = 2, Maximum = 100, Value = 5 };
            Controls.Add(numCommission);

            txtAddress = AddInput("Address", 16, y + 54, 568);

            var btnSave = new Button { Text = "Save Franchise", Size = new Size(140, 34), Location = new Point(598, y + 68) };
            var btnToggle = new Button { Text = "Activate / Deactivate", Size = new Size(160, 34), Location = new Point(750, y + 68) };
            var btnClear = new Button { Text = "New / Clear", Size = new Size(110, 34), Location = new Point(822, 10) };

            btnSave.Click += (_, _) => Save();
            btnToggle.Click += (_, _) => ToggleActive();
            btnClear.Click += (_, _) => ClearForm();

            dgv = new DataGridView { Location = new Point(16, 175), Size = new Size(916, 355) };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgv.Rows[e.RowIndex];
                _selectedId = Convert.ToInt32(row.Cells["FranchiseId"].Value);
                txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
                txtCity.Text = row.Cells["City"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtLicense.Text = row.Cells["LicenseNo"].Value?.ToString() ?? "";
                numCommission.Value = Convert.ToDecimal(row.Cells["CommissionPct"].Value);
            };

            Controls.AddRange(new Control[] { lblTitle, btnSave, btnToggle, btnClear, dgv });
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
            dgv.DataSource = _service.GetAll();
        }

        private void Save()
        {
            try
            {
                _service.SaveFranchise(new Franchise
                {
                    FranchiseId = _selectedId,
                    Name = txtName.Text,
                    City = txtCity.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text,
                    LicenseNo = txtLicense.Text,
                    CommissionPct = numCommission.Value,
                    IsActive = true
                });
                MessageBox.Show("Franchise saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToggleActive()
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["FranchiseId"].Value);
            bool active = Convert.ToBoolean(dgv.CurrentRow.Cells["IsActive"].Value);
            _service.SetActive(id, !active);
            LoadData();
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtName.Clear();
            txtCity.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtLicense.Clear();
            numCommission.Value = 5;
        }
    }
}
