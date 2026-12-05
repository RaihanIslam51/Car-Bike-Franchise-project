using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Admin
{
    public class OrderManageForm : Form
    {
        private readonly OrderService _orderService = new();
        private readonly ReviewService _reviewService = new();
        private DataGridView dgvOrders = null!;
        private DataGridView dgvItems = null!;
        private DataGridView dgvReviews = null!;
        private ComboBox cmbStatus = null!;
        private TextBox txtReply = null!;

        public OrderManageForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Orders & Reviews Management";
            Size = new Size(980, 620);

            var lblOrders = new Label { Text = "Orders", Font = new Font("Segoe UI", 12F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 10) };

            cmbStatus = new ComboBox { Location = new Point(560, 8), Size = new Size(140, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Delivered", "Cancelled" });
            cmbStatus.SelectedIndex = 1;

            var btnUpdateStatus = new Button { Text = "Update Order Status", Size = new Size(160, 30), Location = new Point(710, 6) };
            var btnRefresh = new Button { Text = "Refresh", Size = new Size(85, 30), Location = new Point(880, 6) };

            btnUpdateStatus.Click += (_, _) => UpdateOrderStatus();
            btnRefresh.Click += (_, _) => LoadData();

            dgvOrders = new DataGridView { Location = new Point(16, 42), Size = new Size(600, 230) };
            dgvOrders.SelectionChanged += (_, _) => LoadOrderItems();

            dgvItems = new DataGridView { Location = new Point(628, 42), Size = new Size(336, 230) };

            var lblReviews = new Label { Text = "Customer Reviews (Moderation & Reply)", Font = new Font("Segoe UI", 11F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 286) };
            dgvReviews = new DataGridView { Location = new Point(16, 312), Size = new Size(948, 200) };

            txtReply = new TextBox { Location = new Point(16, 524), Size = new Size(560, 28), PlaceholderText = "Write an official reply to the selected review..." };
            var btnReply = new Button { Text = "Post Reply", Size = new Size(120, 30), Location = new Point(588, 523) };
            var btnToggleVis = new Button { Text = "Hide / Show Review", Size = new Size(160, 30), Location = new Point(720, 523) };

            btnReply.Click += (_, _) =>
            {
                if (dgvReviews.CurrentRow == null) return;
                try
                {
                    int reviewId = Convert.ToInt32(dgvReviews.CurrentRow.Cells["ReviewId"].Value);
                    _reviewService.ReplyToReview(reviewId, txtReply.Text);
                    txtReply.Clear();
                    LoadReviews();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnToggleVis.Click += (_, _) =>
            {
                if (dgvReviews.CurrentRow == null) return;
                int reviewId = Convert.ToInt32(dgvReviews.CurrentRow.Cells["ReviewId"].Value);
                bool visible = Convert.ToBoolean(dgvReviews.CurrentRow.Cells["IsVisible"].Value);
                _reviewService.SetVisibility(reviewId, !visible);
                LoadReviews();
            };

            Controls.AddRange(new Control[]
            {
                lblOrders, cmbStatus, btnUpdateStatus, btnRefresh,
                dgvOrders, dgvItems, lblReviews, dgvReviews,
                txtReply, btnReply, btnToggleVis
            });
        }

        private void LoadData()
        {
            dgvOrders.DataSource = _orderService.GetManageableOrders();
            LoadOrderItems();
            LoadReviews();
        }

        private void LoadOrderItems()
        {
            if (dgvOrders.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            dgvItems.DataSource = _orderService.GetOrderItems(orderId);
        }

        private void LoadReviews() => dgvReviews.DataSource = _reviewService.GetModerationReviews();

        private void UpdateOrderStatus()
        {
            if (dgvOrders.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            string newStatus = cmbStatus.SelectedItem?.ToString() ?? "Confirmed";
            _orderService.UpdateStatus(orderId, newStatus);
            MessageBox.Show($"Order #{orderId} updated to {newStatus}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
    }
}
