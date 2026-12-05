using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class BrowseForm : Form
    {
        private readonly VehicleService _vehicleService = new();
        private readonly BrandService _brandService = new();
        private readonly CartService _cartService = new();

        private ComboBox cmbType = null!, cmbBrand = null!, cmbFuel = null!, cmbTrans = null!, cmbCond = null!, cmbSort = null!;
        private TextBox txtKeyword = null!, txtCity = null!;
        private NumericUpDown numMinPrice = null!, numMaxPrice = null!, numMinYear = null!, numMinRating = null!;
        private Label lblCount = null!;
        private DataGridView dgv = null!;

        public BrowseForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadBrands();
            ApplyFilters();
        }

        private void BuildUi()
        {
            Text = "Browse Vehicles";
            Size = new Size(1020, 620);

            var lblTitle = new Label { Text = "Browse Available Cars & Bikes", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 10) };

            cmbType = AddCombo("Type", 16, 46, 90, new[] { "All", "Car", "Bike" });
            cmbType.SelectedIndexChanged += (_, _) => LoadBrands();

            Controls.Add(new Label { Text = "Brand", AutoSize = true, Location = new Point(116, 46) });
            cmbBrand = new ComboBox { Location = new Point(116, 66), Size = new Size(120, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbBrand);

            txtKeyword = AddText("Keyword", 246, 46, 130);
            txtCity = AddText("City", 386, 46, 100);
            cmbFuel = AddCombo("Fuel", 496, 46, 95, new[] { "All", "Petrol", "Octane", "Diesel", "Hybrid", "Electric", "CNG" });
            cmbTrans = AddCombo("Transmission", 601, 46, 105, new[] { "All", "Automatic", "Manual", "CVT", "Semi-Automatic" });
            cmbCond = AddCombo("Condition", 716, 46, 95, new[] { "All", "New", "Like New", "Good", "Used", "Fair" });
            cmbSort = AddCombo("Sort By", 821, 46, 165, new[]
            {
                "Newest", "Price: Low to High", "Price: High to Low", "Year: Newest", "Mileage: Lowest", "Rating: Highest"
            });

            numMinPrice = AddNum("Min Price", 16, 102, 120, 0, 100000000, 0);
            numMaxPrice = AddNum("Max Price", 146, 102, 120, 0, 100000000, 0);
            numMinYear = AddNum("Min Year", 276, 102, 85, 0, 2100, 0);
            numMinRating = AddNum("Min Rating (0-5)", 371, 102, 100, 0, 5, 0);

            var btnSearch = new Button { Text = "Apply Filters", Size = new Size(120, 32), Location = new Point(490, 118) };
            var btnReset = new Button { Text = "Reset", Size = new Size(85, 32), Location = new Point(620, 118) };
            var btnDetails = new Button { Text = "View Details", Size = new Size(120, 32), Location = new Point(720, 118) };
            var btnAddCart = new Button { Text = "Add to Cart", Size = new Size(135, 32), Location = new Point(850, 118) };

            if (Session.CurrentUser?.Role != "Customer")
                btnAddCart.Visible = false;

            btnSearch.Click += (_, _) => ApplyFilters();
            btnReset.Click += (_, _) => ResetFilters();
            btnDetails.Click += (_, _) => ViewSelectedDetails();
            btnAddCart.Click += (_, _) => AddSelectedToCart();

            lblCount = new Label { Text = "0 vehicles found", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(16, 162) };

            dgv = new DataGridView { Location = new Point(16, 186), Size = new Size(970, 385) };
            dgv.CellDoubleClick += (_, _) => ViewSelectedDetails();

            Controls.AddRange(new Control[] { lblTitle, btnSearch, btnReset, btnDetails, btnAddCart, lblCount, dgv });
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

        private TextBox AddText(string label, int x, int y, int w)
        {
            Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y) });
            var tb = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 26) };
            Controls.Add(tb);
            return tb;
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
            string? type = cmbType.SelectedItem?.ToString();
            if (type == "All") type = null;
            DataTable dt = _brandService.GetAll(type);
            DataTable withAll = dt.Clone();
            withAll.Rows.Add(0, "All", "");
            foreach (DataRow r in dt.Rows)
                withAll.ImportRow(r);

            cmbBrand.DataSource = withAll;
            cmbBrand.DisplayMember = "BrandName";
            cmbBrand.ValueMember = "BrandId";
        }

        private void ApplyFilters()
        {
            string? type = cmbType.SelectedItem?.ToString() == "All" ? null : cmbType.SelectedItem?.ToString();
            int? brandId = cmbBrand.SelectedValue != null && Convert.ToInt32(cmbBrand.SelectedValue) > 0
                ? Convert.ToInt32(cmbBrand.SelectedValue)
                : null;
            decimal? minPrice = numMinPrice.Value > 0 ? numMinPrice.Value : null;
            decimal? maxPrice = numMaxPrice.Value > 0 ? numMaxPrice.Value : null;
            int? minYear = numMinYear.Value > 0 ? (int)numMinYear.Value : null;
            string? fuel = cmbFuel.SelectedItem?.ToString() == "All" ? null : cmbFuel.SelectedItem?.ToString();
            string? trans = cmbTrans.SelectedItem?.ToString() == "All" ? null : cmbTrans.SelectedItem?.ToString();
            string? cond = cmbCond.SelectedItem?.ToString() == "All" ? null : cmbCond.SelectedItem?.ToString();
            string? city = string.IsNullOrWhiteSpace(txtCity.Text) ? null : txtCity.Text.Trim();
            decimal? minRating = numMinRating.Value > 0 ? numMinRating.Value : null;
            string sort = cmbSort.SelectedItem?.ToString() ?? "Newest";

            DataTable result = _vehicleService.SearchAvailable(
                type, brandId, minPrice, maxPrice, minYear, fuel, trans, cond, city, minRating, txtKeyword.Text, sort);

            dgv.DataSource = result;
            lblCount.Text = $"{result.Rows.Count} vehicle(s) found";
        }

        private void ResetFilters()
        {
            cmbType.SelectedIndex = 0;
            LoadBrands();
            txtKeyword.Clear();
            txtCity.Clear();
            cmbFuel.SelectedIndex = 0;
            cmbTrans.SelectedIndex = 0;
            cmbCond.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            numMinPrice.Value = 0;
            numMaxPrice.Value = 0;
            numMinYear.Value = 0;
            numMinRating.Value = 0;
            ApplyFilters();
        }

        private void ViewSelectedDetails()
        {
            if (dgv.CurrentRow == null) return;
            int vehicleId = Convert.ToInt32(dgv.CurrentRow.Cells["VehicleId"].Value);
            using var details = new VehicleDetailForm(vehicleId);
            details.ShowDialog(this);
            ApplyFilters();
        }

        private void AddSelectedToCart()
        {
            if (dgv.CurrentRow == null) return;
            int vehicleId = Convert.ToInt32(dgv.CurrentRow.Cells["VehicleId"].Value);
            bool ok = _cartService.AddToCart(vehicleId, out string msg);
            MessageBox.Show(msg, ok ? "Cart" : "Notice", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
