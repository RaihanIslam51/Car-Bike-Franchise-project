using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling
{
    public partial class AdminDashboard : Form
    {
        private readonly ReportService _reportService = new();
        private readonly FranchiseService _franchiseService = new();
        private Label lblFranchiseName = null!;
        private Label lblStock = null!;
        private Label lblPending = null!;
        private Label lblOrders = null!;
        private Label lblRevenue = null!;
        private Label lblRating = null!;
        private DataGridView dgvMonthly = null!;
        private DataGridView dgvTopBrands = null!;

        public AdminDashboard()
        {
            InitializeComponent();
            BuildDashboardUi();
            UiTheme.ApplyToForm(this);
            LoadData();
        }

        private void BuildDashboardUi()
        {
            Text = "Franchise Admin Dashboard";
            Size = new Size(960, 580);

            lblFranchiseName = new Label
            {
                Text = "Franchise Dashboard",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            var btnRefresh = new Button { Text = "Refresh", Size = new Size(100, 32), Location = new Point(830, 10) };
            btnRefresh.Click += (_, _) => LoadData();

            lblStock = CreateKpi("Vehicles In Stock", 16);
            lblPending = CreateKpi("Pending Orders", 202);
            lblOrders = CreateKpi("Total Orders", 388);
            lblRevenue = CreateKpi("Revenue", 574);
            lblRating = CreateKpi("Avg Rating", 760);

            var lblM = new Label { Text = "Monthly Sales", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 140) };
            dgvMonthly = new DataGridView { Location = new Point(16, 165), Size = new Size(450, 355) };

            var lblB = new Label { Text = "Top Selling Brands (Own Franchise)", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(482, 140) };
            dgvTopBrands = new DataGridView { Location = new Point(482, 165), Size = new Size(450, 355) };

            Controls.AddRange(new Control[]
            {
                lblFranchiseName, btnRefresh,
                lblStock, lblPending, lblOrders, lblRevenue, lblRating,
                lblM, dgvMonthly, lblB, dgvTopBrands
            });
        }

        private Label CreateKpi(string title, int x)
        {
            return new Label
            {
                Location = new Point(x, 54),
                Size = new Size(172, 72),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = title + "\n0"
            };
        }

        private void LoadData()
        {
            try
            {
                var franchise = _franchiseService.GetOwnFranchise();
                if (franchise != null)
                    lblFranchiseName.Text = $"{franchise.Name} ({franchise.City}) - Dashboard";

                DataRow kpi = _reportService.GetDashboardKpis();
                lblStock.Text = $"Vehicles In Stock\n{kpi["StockCount"]}";
                lblPending.Text = $"Pending Orders\n{kpi["PendingOrders"]}";
                lblOrders.Text = $"Total Orders\n{kpi["TotalOrders"]}";
                lblRevenue.Text = $"Revenue\n{Convert.ToDecimal(kpi["Revenue"]):N0} BDT";
                lblRating.Text = $"Avg Rating\n{Convert.ToDouble(kpi["AvgRating"]):0.0} / 5";

                DateTime from = DateTime.Today.AddYears(-1);
                DateTime to = DateTime.Now;
                dgvMonthly.DataSource = _reportService.GetMonthlySales(from, to);
                dgvTopBrands.DataSource = _reportService.GetTopBrands(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
