using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class BrandForm : Form
    {
        private readonly BrandService _service = new();
        private DataGridView dgv = null!;
        private TextBox txtBrandName = null!;
        private ComboBox cmbType = null!;
        private int _selectedId = 0;

        public BrandForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Manage Vehicle Brands";
            Size = new Size(680, 480);

            var lblTitle = new Label { Text = "Vehicle Brands", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };

            Controls.Add(new Label { Text = "Brand Name", AutoSize = true, Location = new Point(16, 52) });
            txtBrandName = new TextBox { Location = new Point(16, 72), Size = new Size(220, 26) };

            Controls.Add(new Label { Text = "Vehicle Type", AutoSize = true, Location = new Point(250, 52) });
            cmbType = new ComboBox { Location = new Point(250, 72), Size = new Size(130, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Car", "Bike" });
            cmbType.SelectedIndex = 0;

            var btnSave = new Button { Text = "Save Brand", Size = new Size(120, 32), Location = new Point(396, 68) };
            var btnClear = new Button { Text = "New", Size = new Size(90, 32), Location = new Point(526, 68) };

            btnSave.Click += (_, _) =>
            {
                try
                {
                    _service.SaveBrand(_selectedId, txtBrandName.Text, cmbType.SelectedItem?.ToString() ?? "Car");
                    _selectedId = 0;
                    txtBrandName.Clear();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            btnClear.Click += (_, _) => { _selectedId = 0; txtBrandName.Clear(); };

            dgv = new DataGridView { Location = new Point(16, 118), Size = new Size(632, 310) };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                _selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["BrandId"].Value);
                txtBrandName.Text = dgv.Rows[e.RowIndex].Cells["BrandName"].Value?.ToString() ?? "";
                cmbType.SelectedItem = dgv.Rows[e.RowIndex].Cells["VehicleType"].Value?.ToString();
            };

            Controls.AddRange(new Control[] { lblTitle, txtBrandName, cmbType, btnSave, btnClear, dgv });
        }

        private void LoadData() => dgv.DataSource = _service.GetAll();
    }
}
