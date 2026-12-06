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
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            Text = "Orders & Reviews Management";
            Size = new Size(1000, 640);

            var ordersHeader = new Panel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(0, 0, 0, 6) };
            var lblOrders = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Orders",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false
            };

            cmbStatus = new ComboBox { Size = new Size(145, 30), DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 10, 0) };
            cmbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Delivered", "Cancelled" });
            cmbStatus.SelectedIndex = 1;

            var btnUpdateStatus = new Button { Name = "btnUpdateStatus", Tag = "primary", Text = "Update Order Status", Size = new Size(190, 38), Margin = new Padding(0, 0, 10, 0) };
            var btnRefresh = new Button { Text = "Refresh", Size = new Size(105, 38), Margin = new Padding(0) };

            btnUpdateStatus.Click += (_, _) => UpdateOrderStatus();
            btnRefresh.Click += (_, _) => LoadData();

            topBar.Controls.AddRange(new Control[] { cmbStatus, btnUpdateStatus, btnRefresh });
            ordersHeader.Controls.Add(lblOrders);
            ordersHeader.Controls.Add(topBar);

            var ordersSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 230,
                ColumnCount = 2,
                RowCount = 1
            };
            ordersSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            ordersSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            ordersSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dgvOrders = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
            dgvOrders.SelectionChanged += (_, _) => LoadOrderItems();
            dgvItems = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(10, 0, 0, 0) };

            ordersSplit.Controls.Add(dgvOrders, 0, 0);
            ordersSplit.Controls.Add(dgvItems, 1, 0);

            var lblReviews = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = "Customer Reviews (Moderation & Reply)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(0, 6, 0, 4)
            };

            var bottomPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0)
            };
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtReply = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 12, 4),
                PlaceholderText = "Write an official reply to the selected review..."
            };

            var bottomActions = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(0)
            };

            var btnReply = new Button { Name = "btnReply", Tag = "primary", Text = "Post Reply", Size = new Size(135, 38), Margin = new Padding(0, 0, 10, 0) };
            var btnToggleVis = new Button { Text = "Hide / Show Review", Size = new Size(185, 38), Margin = new Padding(0) };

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

            bottomActions.Controls.AddRange(new Control[] { btnReply, btnToggleVis });
            bottomPanel.Controls.Add(txtReply, 0, 0);
            bottomPanel.Controls.Add(bottomActions, 1, 0);

            dgvReviews = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgvReviews);
            Controls.Add(bottomPanel);
            Controls.Add(lblReviews);
            Controls.Add(ordersSplit);
            Controls.Add(ordersHeader);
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
