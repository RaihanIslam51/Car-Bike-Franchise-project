using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class SADashboardForm : Form
    {
        private readonly ReportService _reportService = new();
        private Label lblFranchises = null!;
        private Label lblStock = null!;
        private Label lblOrders = null!;
        private Label lblRevenue = null!;
        private Label lblRating = null!;
        private DataGridView dgvFranchises = null!;
        private DataGridView dgvMonthly = null!;
        private DataGridView dgvTopBrands = null!;

        public SADashboardForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadDashboard();
        }

        private void BuildUi()
        {
            Text = "Super Admin Dashboard";
            Size = new Size(980, 620);

            var lblTitle = new Label
            {
                Text = "Company-Wide Overview (Super Admin)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 12)
            };

            var btnRefresh = new Button { Text = "Refresh", Size = new Size(100, 32), Location = new Point(850, 10) };
            btnRefresh.Click += (_, _) => LoadDashboard();

            lblFranchises = CreateKpiBox("Active Franchises", 16);
            lblStock = CreateKpiBox("Vehicles In Stock", 206);
            lblOrders = CreateKpiBox("Total Orders", 396);
            lblRevenue = CreateKpiBox("Total Revenue", 586);
            lblRating = CreateKpiBox("Avg Rating", 776);

            var lblFrPerf = new Label { Text = "Franchise Performance & Royalty", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 138) };
            dgvFranchises = new DataGridView { Location = new Point(16, 162), Size = new Size(934, 175) };

            var lblMon = new Label { Text = "Monthly Sales", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 350) };
            dgvMonthly = new DataGridView { Location = new Point(16, 374), Size = new Size(455, 195) };

            var lblTop = new Label { Text = "Top 5 Brands", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(495, 350) };
            dgvTopBrands = new DataGridView { Location = new Point(495, 374), Size = new Size(455, 195) };

            Controls.AddRange(new Control[]
            {
                lblTitle, btnRefresh,
                lblFranchises, lblStock, lblOrders, lblRevenue, lblRating,
                lblFrPerf, dgvFranchises, lblMon, dgvMonthly, lblTop, dgvTopBrands
            });
        }

        private Label CreateKpiBox(string title, int x)
        {
            var lbl = new Label
            {
                Location = new Point(x, 54),
                Size = new Size(176, 70),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = title + "\n0"
            };
            return lbl;
        }

        private void LoadDashboard()
        {
            try
            {
                DataRow kpi = _reportService.GetDashboardKpis();
                lblFranchises.Text = $"Active Franchises\n{kpi["ActiveFranchises"]}";
                lblStock.Text = $"Vehicles In Stock\n{kpi["StockCount"]}";
                lblOrders.Text = $"Total Orders\n{kpi["TotalOrders"]}";
                lblRevenue.Text = $"Total Revenue\n{Convert.ToDecimal(kpi["Revenue"]):N0} BDT";
                lblRating.Text = $"Avg Rating\n{Convert.ToDouble(kpi["AvgRating"]):0.0} / 5";

                DateTime from = DateTime.Today.AddYears(-1);
                DateTime to = DateTime.Now;
                dgvFranchises.DataSource = _reportService.GetFranchisePerformance(from, to);
                dgvMonthly.DataSource = _reportService.GetMonthlySales(from, to);
                dgvTopBrands.DataSource = _reportService.GetTopBrands(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
