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
            UiTheme.ApplyToForm(this);
        }

        private void BuildUi()
        {
            Text = "Vehicle Details";
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 54, Tag = "header" };
            var lblHeader = new Label { Text = "Vehicle Details", Font = new Font("Segoe UI", 13F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 14) };
            header.Controls.Add(lblHeader);

            DataTable dt = _vehicleService.GetDetails(_vehicleId);
            if (dt.Rows.Count == 0)
            {
                Controls.Add(header);
                Controls.Add(new Label { Text = "Vehicle not found.", Location = new Point(20, 80), AutoSize = true });
                return;
            }

            DataRow r = dt.Rows[0];
            lblHeader.Text = $"{r["BrandName"]} {r["Model"]} ({r["ManufactureYear"]})";

            var pic = new PictureBox
            {
                Location = new Point(20, 70),
                Size = new Size(240, 170),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            string? imgPath = r["ImageUrl"] == DBNull.Value ? null : r["ImageUrl"].ToString();
            if (!string.IsNullOrWhiteSpace(imgPath) && File.Exists(imgPath))
                pic.ImageLocation = imgPath;

            var txtSpecs = new TextBox
            {
                Location = new Point(276, 70),
                Size = new Size(448, 170),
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

            var lblReviews = new Label { Text = "Customer Reviews", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 254) };
            var dgvReviews = new DataGridView
            {
                Location = new Point(20, 280),
                Size = new Size(704, 175),
                DataSource = _reviewService.GetVehicleReviews(_vehicleId)
            };

            var btnAddCart = new Button { Text = "Add to Cart", Size = new Size(150, 36), Location = new Point(20, 470) };
            var btnClose = new Button { Text = "Close", Size = new Size(110, 36), Location = new Point(614, 470) };

            if (Session.CurrentUser?.Role != "Customer" || r["Status"].ToString() != "Available")
                btnAddCart.Enabled = false;

            btnAddCart.Click += (_, _) =>
            {
                bool ok = _cartService.AddToCart(_vehicleId, out string msg);
                MessageBox.Show(msg, ok ? "Cart" : "Notice", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };
            btnClose.Click += (_, _) => Close();

            Controls.AddRange(new Control[] { header, pic, txtSpecs, lblReviews, dgvReviews, btnAddCart, btnClose });
        }
    }
}
