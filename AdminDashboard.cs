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
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildDashboardUi()
        {
            Text = "Franchise Admin Dashboard";
            Size = new Size(960, 600);

            var headerBar = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(0, 0, 0, 8) };
            lblFranchiseName = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Franchise Dashboard",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnRefresh = new Button { Text = "Refresh", Dock = DockStyle.Right, Width = 115 };
            btnRefresh.Click += (_, _) => LoadData();
            headerBar.Controls.Add(lblFranchiseName);
            headerBar.Controls.Add(btnRefresh);

            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 5,
                RowCount = 1
            };
            for (int i = 0; i < 5; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblStock = CreateKpi("Vehicles In Stock");
            lblPending = CreateKpi("Pending Orders");
            lblOrders = CreateKpi("Total Orders");
            lblRevenue = CreateKpi("Revenue");
            lblRating = CreateKpi("Avg Rating");

            kpiGrid.Controls.Add(lblStock, 0, 0);
            kpiGrid.Controls.Add(lblPending, 1, 0);
            kpiGrid.Controls.Add(lblOrders, 2, 0);
            kpiGrid.Controls.Add(lblRevenue, 3, 0);
            kpiGrid.Controls.Add(lblRating, 4, 0);

            var chartsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            chartsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            chartsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblM = new Label { Text = "Monthly Sales", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
            dgvMonthly = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 0) };

            var lblB = new Label { Text = "Top Selling Brands (Own Franchise)", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, Margin = new Padding(8, 0, 0, 0) };
            dgvTopBrands = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(8, 4, 0, 0) };

            chartsGrid.Controls.Add(lblM, 0, 0);
            chartsGrid.Controls.Add(lblB, 1, 0);
            chartsGrid.Controls.Add(dgvMonthly, 0, 1);
            chartsGrid.Controls.Add(dgvTopBrands, 1, 1);

            Controls.Add(chartsGrid);
            Controls.Add(kpiGrid);
            Controls.Add(headerBar);
        }

        private static Label CreateKpi(string title)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 8, 8),
                Tag = "kpi",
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
