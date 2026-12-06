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
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Manage Franchises";
            Size = new Size(980, 600);

            var headerBar = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(0, 0, 0, 8) };
            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Franchise Management",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnClear = new Button { Text = "New / Clear", Dock = DockStyle.Right, Width = 125 };
            btnClear.Click += (_, _) => ClearForm();
            headerBar.Controls.Add(lblTitle);
            headerBar.Controls.Add(btnClear);

            var formCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(14, 12, 14, 8),
                Margin = new Padding(0, 0, 0, 12),
                Tag = "white"
            };

            txtName = new TextBox();
            txtCity = new TextBox();
            txtPhone = new TextBox();
            txtLicense = new TextBox();
            numCommission = new NumericUpDown { DecimalPlaces = 2, Maximum = 100, Value = 5 };
            txtAddress = new TextBox();

            formCard.Controls.Add(Theme.CreateFieldBlock("Franchise Name", txtName, 210));
            formCard.Controls.Add(Theme.CreateFieldBlock("City", txtCity, 145));
            formCard.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 150));
            formCard.Controls.Add(Theme.CreateFieldBlock("License No", txtLicense, 160));
            formCard.Controls.Add(Theme.CreateFieldBlock("Commission %", numCommission, 130));
            formCard.Controls.Add(Theme.CreateFieldBlock("Address", txtAddress, 440));

            var btnSave = new Button { Name = "btnSave", Tag = "primary", Text = "Save Franchise", Size = new Size(155, 38), Margin = new Padding(0, 22, 10, 6) };
            var btnToggle = new Button { Text = "Activate / Deactivate", Size = new Size(200, 38), Margin = new Padding(0, 22, 0, 6) };
            btnSave.Click += (_, _) => Save();
            btnToggle.Click += (_, _) => ToggleActive();
            formCard.Controls.Add(btnSave);
            formCard.Controls.Add(btnToggle);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            dgv = new DataGridView { Dock = DockStyle.Fill };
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

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(formCard);
            Controls.Add(headerBar);
        }

        private void LoadData() => dgv.DataSource = _service.GetAll();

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
