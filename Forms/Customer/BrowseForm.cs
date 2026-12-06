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
            Theme.ApplyTheme(this);
            LoadBrands();
            ApplyFilters();
        }

        private void BuildUi()
        {
            Text = "Browse Vehicles";
            Size = new Size(1020, 640);

            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "Browse Available Cars & Bikes",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var filterCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(12, 10, 12, 8),
                Tag = "white"
            };

            cmbType = CreateCombo(new[] { "All", "Car", "Bike" });
            cmbType.SelectedIndexChanged += (_, _) => LoadBrands();
            cmbBrand = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            txtKeyword = new TextBox();
            txtCity = new TextBox();
            cmbFuel = CreateCombo(new[] { "All", "Petrol", "Octane", "Diesel", "Hybrid", "Electric", "CNG" });
            cmbTrans = CreateCombo(new[] { "All", "Automatic", "Manual", "CVT", "Semi-Automatic" });
            cmbCond = CreateCombo(new[] { "All", "New", "Like New", "Good", "Used", "Fair" });
            cmbSort = CreateCombo(new[]
            {
                "Newest", "Price: Low to High", "Price: High to Low", "Year: Newest", "Mileage: Lowest", "Rating: Highest"
            });

            numMinPrice = new NumericUpDown { Minimum = 0, Maximum = 100000000, Value = 0 };
            numMaxPrice = new NumericUpDown { Minimum = 0, Maximum = 100000000, Value = 0 };
            numMinYear = new NumericUpDown { Minimum = 0, Maximum = 2100, Value = 0 };
            numMinRating = new NumericUpDown { Minimum = 0, Maximum = 5, Value = 0 };

            filterCard.Controls.Add(Theme.CreateFieldBlock("Type", cmbType, 90));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Brand", cmbBrand, 125));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Keyword", txtKeyword, 130));
            filterCard.Controls.Add(Theme.CreateFieldBlock("City", txtCity, 105));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Fuel", cmbFuel, 100));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Transmission", cmbTrans, 120));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Condition", cmbCond, 100));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Sort By", cmbSort, 165));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Price", numMinPrice, 115));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Max Price", numMaxPrice, 115));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Year", numMinYear, 90));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Rating (0-5)", numMinRating, 115));

            var btnSearch = new Button { Name = "btnSearch", Tag = "primary", Text = "Apply Filters", Size = new Size(135, 38), Margin = new Padding(0, 22, 8, 6) };
            var btnReset = new Button { Text = "Reset", Size = new Size(90, 38), Margin = new Padding(0, 22, 8, 6) };
            var btnDetails = new Button { Text = "View Details", Size = new Size(130, 38), Margin = new Padding(0, 22, 8, 6) };
            var btnAddCart = new Button { Name = "btnAddCart", Tag = "primary", Text = "Add to Cart", Size = new Size(135, 38), Margin = new Padding(0, 22, 0, 6) };

            if (Session.CurrentUser?.Role != "Customer")
                btnAddCart.Visible = false;

            btnSearch.Click += (_, _) => ApplyFilters();
            btnReset.Click += (_, _) => ResetFilters();
            btnDetails.Click += (_, _) => ViewSelectedDetails();
            btnAddCart.Click += (_, _) => AddSelectedToCart();

            filterCard.Controls.AddRange(new Control[] { btnSearch, btnReset, btnDetails, btnAddCart });

            lblCount = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                Text = "0 vehicles found",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgv = new DataGridView { Dock = DockStyle.Fill };
            dgv.CellDoubleClick += (_, _) => ViewSelectedDetails();

            Controls.Add(dgv);
            Controls.Add(lblCount);
            Controls.Add(filterCard);
            Controls.Add(lblTitle);
        }

        private static ComboBox CreateCombo(string[] items)
        {
            var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            return cb;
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
