using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class MyOrdersForm : Form
    {
        private readonly OrderService _orderService = new();
        private readonly ReviewService _reviewService = new();
        private DataGridView dgvOrders = null!;
        private DataGridView dgvItems = null!;

        public MyOrdersForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadOrders();
        }

        private void BuildUi()
        {
            Text = "My Orders";
            Size = new Size(940, 560);

            var lblTitle = new Label { Text = "My Order History", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };
            var btnRefresh = new Button { Text = "Refresh", Size = new Size(95, 32), Location = new Point(820, 10) };
            btnRefresh.Click += (_, _) => LoadOrders();

            dgvOrders = new DataGridView { Location = new Point(16, 52), Size = new Size(900, 220) };
            dgvOrders.SelectionChanged += (_, _) => LoadItems();

            var lblItems = new Label { Text = "Order Items (Select an item from a Delivered order to review)", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 286) };
            dgvItems = new DataGridView { Location = new Point(16, 312), Size = new Size(900, 155) };

            var btnReview = new Button { Text = "Write / Edit Review for Selected Vehicle", Size = new Size(270, 36), Location = new Point(16, 478) };
            btnReview.Click += (_, _) => OpenReview();

            Controls.AddRange(new Control[] { lblTitle, btnRefresh, dgvOrders, lblItems, dgvItems, btnReview });
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = _orderService.GetMyOrders();
            LoadItems();
        }

        private void LoadItems()
        {
            if (dgvOrders.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            dgvItems.DataSource = _orderService.GetOrderItems(orderId);
        }

        private void OpenReview()
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Select a vehicle item first.", "Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int vehicleId = Convert.ToInt32(dgvItems.CurrentRow.Cells["VehicleId"].Value);
            if (!_reviewService.CanCustomerReview(vehicleId))
            {
                MessageBox.Show("You can only review a vehicle after the order status is Delivered.", "Review Gated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string vehicleName = $"{dgvItems.CurrentRow.Cells["BrandName"].Value} {dgvItems.CurrentRow.Cells["Model"].Value}";
            using var rf = new ReviewForm(vehicleId, vehicleName);
            rf.ShowDialog(this);
        }
    }
}
