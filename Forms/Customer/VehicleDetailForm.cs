using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class VehicleDetailForm : Form
    {
        private readonly VehicleService _vehicleService = new();
        private readonly ReviewService _reviewService = new();
        private readonly CartService _cartService = new();
        private readonly int _vehicleId;

        public VehicleDetailForm(int vehicleId)
        {
            _vehicleId = vehicleId;
            BuildUi();
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            Text = "Vehicle Details";
            ClientSize = new Size(820, 600);
            MinimumSize = new Size(760, 560);
            StartPosition = FormStartPosition.CenterParent;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(22, 12, 22, 12), Tag = "header" };
            var lblHeader = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Vehicle Details",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(lblHeader);

            var accentStripe = new Panel { Dock = DockStyle.Top, Height = 3, Tag = "accent" };

            DataTable dt = _vehicleService.GetDetails(_vehicleId);
            if (dt.Rows.Count == 0)
            {
                Controls.Add(new Label { Text = "Vehicle not found.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
                Controls.Add(accentStripe);
                Controls.Add(header);
                return;
            }

            DataRow r = dt.Rows[0];
            lblHeader.Text = $"{r["BrandName"]} {r["Model"]} ({r["ManufactureYear"]})";

            var topSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 205,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(22, 16, 22, 10)
            };
            topSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 265));
            topSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            string? imgPath = r["ImageUrl"] == DBNull.Value ? null : r["ImageUrl"].ToString();
            if (!string.IsNullOrWhiteSpace(imgPath) && File.Exists(imgPath))
                pic.ImageLocation = imgPath;

            var txtSpecs = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text =
                    $"Type: {r["VehicleType"]}   |   Price: {Convert.ToDecimal(r["Price"]):N0} BDT\r\n" +
                    $"Mileage: {r["Mileage"]} km   |   Fuel: {r["FuelType"]}   |   Transmission: {r["Transmission"]}\r\n" +
                    $"Color: {r["Color"]}   |   Condition: {r["Condition"]}   |   Reg No: {r["RegistrationNo"]}\r\n" +
                    $"Franchise: {r["FranchiseName"]} ({r["City"]}) - {r["FranchisePhone"]}\r\n" +
                    $"Rating: {Convert.ToDouble(r["AvgRating"]):0.0} / 5 ({r["ReviewCount"]} reviews)\r\n" +
                    $"Description: {r["Description"]}"
            };

            topSplit.Controls.Add(pic, 0, 0);
            topSplit.Controls.Add(txtSpecs, 1, 0);

            var lblReviews = new Label
            {
                Dock = DockStyle.Top,
                Height = 34,
                Text = "Customer Reviews",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Padding = new Padding(22, 4, 22, 4),
                TextAlign = ContentAlignment.BottomLeft
            };

            var reviewsContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(22, 4, 22, 12) };
            var dgvReviews = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = _reviewService.GetVehicleReviews(_vehicleId)
            };
            reviewsContainer.Controls.Add(dgvReviews);

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = 68, Padding = new Padding(22, 14, 22, 14), Tag = "white" };
            var btnAddCart = new Button { Name = "btnAddCart", Tag = "primary", Text = "Add to Cart", Dock = DockStyle.Left, Width = 165 };
            var btnClose = new Button { Text = "Close", Dock = DockStyle.Right, Width = 125 };

            if (Session.CurrentUser?.Role != "Customer" || r["Status"].ToString() != "Available")
                btnAddCart.Enabled = false;

            btnAddCart.Click += (_, _) =>
            {
                bool ok = _cartService.AddToCart(_vehicleId, out string msg);
                MessageBox.Show(msg, ok ? "Cart" : "Notice", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };
            btnClose.Click += (_, _) => Close();

            bottomBar.Controls.Add(btnAddCart);
            bottomBar.Controls.Add(btnClose);

            Controls.Add(reviewsContainer);
            Controls.Add(lblReviews);
            Controls.Add(topSplit);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
        }
    }
}
