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
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Manage Vehicle Brands";
            Size = new Size(760, 520);

            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "Vehicle Brands",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var formCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(14, 12, 14, 8),
                Tag = "white"
            };

            txtBrandName = new TextBox();
            cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Car", "Bike" });
            cmbType.SelectedIndex = 0;

            formCard.Controls.Add(Theme.CreateFieldBlock("Brand Name", txtBrandName, 220));
            formCard.Controls.Add(Theme.CreateFieldBlock("Vehicle Type", cmbType, 140));

            var btnSave = new Button { Name = "btnSave", Tag = "primary", Text = "Save Brand", Size = new Size(135, 38), Margin = new Padding(0, 22, 10, 6) };
            var btnClear = new Button { Text = "New", Size = new Size(100, 38), Margin = new Padding(0, 22, 0, 6) };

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

            formCard.Controls.Add(btnSave);
            formCard.Controls.Add(btnClear);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            dgv = new DataGridView { Dock = DockStyle.Fill };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                _selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["BrandId"].Value);
                txtBrandName.Text = dgv.Rows[e.RowIndex].Cells["BrandName"].Value?.ToString() ?? "";
                cmbType.SelectedItem = dgv.Rows[e.RowIndex].Cells["VehicleType"].Value?.ToString();
            };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(formCard);
            Controls.Add(lblTitle);
        }

        private void LoadData() => dgv.DataSource = _service.GetAll();
    }
}
