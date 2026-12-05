using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.Forms.Admin
{
    public class VehicleForm : Form
    {
        private readonly VehicleService _vehicleService = new();
        private readonly BrandService _brandService = new();
        private DataGridView dgv = null!;
        private ComboBox cmbType = null!, cmbBrand = null!, cmbFuel = null!, cmbTrans = null!, cmbCond = null!, cmbStatus = null!;
        private TextBox txtModel = null!, txtColor = null!, txtRegNo = null!, txtDesc = null!, txtImageUrl = null!;
        private NumericUpDown numYear = null!, numPrice = null!, numMileage = null!;
        private int _selectedId = 0;

        public VehicleForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadBrands();
            LoadVehicles();
        }

        private void BuildUi()
        {
            Text = "Manage Franchise Vehicles";
            Size = new Size(1020, 620);

            var lblTitle = new Label { Text = "Vehicle Inventory (Own Franchise)", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 10) };

            cmbType = AddCombo("Type", 16, 46, 100, new[] { "Car", "Bike" });
            cmbType.SelectedIndexChanged += (_, _) => LoadBrands();

            Controls.Add(new Label { Text = "Brand", AutoSize = true, Location = new Point(126, 46) });
            cmbBrand = new ComboBox { Location = new Point(126, 66), Size = new Size(130, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbBrand);

            txtModel = AddText("Model", 266, 46, 150);
            numYear = AddNum("Year", 426, 46, 80, 1990, 2100, 2020);
            numPrice = AddNum("Price (BDT)", 516, 46, 130, 1000, 100000000, 500000);
            numMileage = AddNum("Mileage (km)", 656, 46, 110, 0, 1000000, 15000);
            cmbFuel = AddCombo("Fuel", 776, 46, 100, new[] { "Petrol", "Octane", "Diesel", "Hybrid", "Electric", "CNG" });
            cmbTrans = AddCombo("Transmission", 886, 46, 110, new[] { "Automatic", "Manual", "CVT", "Semi-Automatic" });

            txtColor = AddText("Color", 16, 102, 110);
            cmbCond = AddCombo("Condition", 136, 102, 110, new[] { "Like New", "Good", "Used", "New", "Fair" });
            txtRegNo = AddText("Registration No", 256, 102, 150);
            cmbStatus = AddCombo("Status", 416, 102, 110, new[] { "Available", "Reserved", "Sold" });
            txtImageUrl = AddText("Image Path", 536, 102, 230);

            var btnBrowse = new Button { Text = "Browse...", Size = new Size(85, 28), Location = new Point(772, 121) };
            btnBrowse.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtImageUrl.Text = ofd.FileName;
            };

            txtDesc = AddText("Description", 16, 156, 510);

            var btnSave = new Button { Text = "Save Vehicle", Size = new Size(125, 32), Location = new Point(540, 172) };
            var btnDelete = new Button { Text = "Delete (Soft)", Size = new Size(125, 32), Location = new Point(675, 172) };
            var btnClear = new Button { Text = "New / Clear", Size = new Size(110, 32), Location = new Point(810, 172) };

            btnSave.Click += (_, _) => Save();
            btnDelete.Click += (_, _) => SoftDelete();
            btnClear.Click += (_, _) => ClearForm();

            dgv = new DataGridView { Location = new Point(16, 220), Size = new Size(980, 345) };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                _selectedId = Convert.ToInt32(r.Cells["VehicleId"].Value);
                cmbType.SelectedItem = r.Cells["VehicleType"].Value?.ToString();
                LoadBrands();
                cmbBrand.SelectedValue = Convert.ToInt32(r.Cells["BrandId"].Value);
                txtModel.Text = r.Cells["Model"].Value?.ToString() ?? "";
                numYear.Value = Convert.ToDecimal(r.Cells["ManufactureYear"].Value);
                numPrice.Value = Convert.ToDecimal(r.Cells["Price"].Value);
                numMileage.Value = Convert.ToDecimal(r.Cells["Mileage"].Value);
                cmbFuel.SelectedItem = r.Cells["FuelType"].Value?.ToString();
                cmbTrans.SelectedItem = r.Cells["Transmission"].Value?.ToString();
                txtColor.Text = r.Cells["Color"].Value?.ToString() ?? "";
                cmbCond.SelectedItem = r.Cells["Condition"].Value?.ToString();
                txtRegNo.Text = r.Cells["RegistrationNo"].Value?.ToString() ?? "";
                cmbStatus.SelectedItem = r.Cells["Status"].Value?.ToString();
                txtImageUrl.Text = r.Cells["ImageUrl"].Value?.ToString() ?? "";
                txtDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
            };

            Controls.AddRange(new Control[] { lblTitle, btnBrowse, btnSave, btnDelete, btnClear, dgv });
        }

        private TextBox AddText(string label, int x, int y, int w)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y) });
            var tb = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 26) };
            Controls.Add(tb);
            return tb;
        }

        private ComboBox AddCombo(string label, int x, int y, int w, string[] items)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y) });
            var cb = new ComboBox { Location = new Point(x, y + 20), Size = new Size(w, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            Controls.Add(cb);
            return cb;
        }

        private NumericUpDown AddNum(string label, int x, int y, int w, decimal min, decimal max, decimal val)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y) });
            var nud = new NumericUpDown { Location = new Point(x, y + 20), Size = new Size(w, 26), Minimum = min, Maximum = max, Value = val };
            Controls.Add(nud);
            return nud;
        }

        private void LoadBrands()
        {
            string type = cmbType.SelectedItem?.ToString() ?? "Car";
            cmbBrand.DataSource = _brandService.GetAll(type);
            cmbBrand.DisplayMember = "BrandName";
            cmbBrand.ValueMember = "BrandId";
        }

        private void LoadVehicles() => dgv.DataSource = _vehicleService.GetManageableVehicles();

        private void Save()
        {
            try
            {
                if (cmbBrand.SelectedValue == null)
                {
                    MessageBox.Show("Please select a brand.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _vehicleService.SaveVehicle(new Vehicle
                {
                    VehicleId = _selectedId,
                    BrandId = Convert.ToInt32(cmbBrand.SelectedValue),
                    VehicleType = cmbType.SelectedItem?.ToString() ?? "Car",
                    Model = txtModel.Text,
                    ManufactureYear = (int)numYear.Value,
                    Price = numPrice.Value,
                    Mileage = (int)numMileage.Value,
                    FuelType = cmbFuel.SelectedItem?.ToString() ?? "Petrol",
                    Transmission = cmbTrans.SelectedItem?.ToString() ?? "Manual",
                    Color = txtColor.Text,
                    Condition = cmbCond.SelectedItem?.ToString() ?? "Good",
                    RegistrationNo = txtRegNo.Text,
                    Status = cmbStatus.SelectedItem?.ToString() ?? "Available",
                    ImageUrl = string.IsNullOrWhiteSpace(txtImageUrl.Text) ? null : txtImageUrl.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDesc.Text) ? null : txtDesc.Text.Trim()
                });

                MessageBox.Show("Vehicle saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadVehicles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SoftDelete()
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Soft-delete selected vehicle?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _vehicleService.DeleteVehicle(_selectedId);
                ClearForm();
                LoadVehicles();
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtModel.Clear();
            txtColor.Clear();
            txtRegNo.Clear();
            txtDesc.Clear();
            txtImageUrl.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
