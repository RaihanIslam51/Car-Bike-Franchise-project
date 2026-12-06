using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class CartForm : Form
    {
        private readonly CartService _cartService = new();
        private DataGridView dgv = null!;
        private Label lblTotal = null!;

        public CartForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadCart();
        }

        private void BuildUi()
        {
            Text = "My Shopping Cart";
            Size = new Size(900, 540);

            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "My Cart",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                Padding = new Padding(14, 10, 14, 10),
                Tag = "white"
            };

            lblTotal = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Total: 0 BDT",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var actionBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Tag = "white"
            };

            var btnRemove = new Button { Text = "Remove Selected", Size = new Size(170, 38), Margin = new Padding(0, 0, 12, 0) };
            var btnCheckout = new Button { Name = "btnCheckout", Tag = "primary", Text = "Proceed to Checkout", Size = new Size(210, 38), Margin = new Padding(0) };

            btnRemove.Click += (_, _) =>
            {
                if (dgv.CurrentRow == null) return;
                int cartItemId = Convert.ToInt32(dgv.CurrentRow.Cells["CartItemId"].Value);
                _cartService.RemoveItem(cartItemId);
                LoadCart();
            };

            btnCheckout.Click += (_, _) =>
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Your cart is empty.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var checkout = new CheckoutForm();
                checkout.ShowDialog(this);
                LoadCart();
            };

            actionBar.Controls.AddRange(new Control[] { btnRemove, btnCheckout });
            bottomBar.Controls.Add(lblTotal);
            bottomBar.Controls.Add(actionBar);

            var spacer = new Panel { Dock = DockStyle.Bottom, Height = 10 };

            dgv = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(bottomBar);
            Controls.Add(lblTitle);
        }

        private void LoadCart()
        {
            DataTable dt = _cartService.GetMyCart();
            dgv.DataSource = dt;
            decimal total = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["Price"]));
            lblTotal.Text = $"Total ({dt.Rows.Count} item(s)): {total:N0} BDT";
        }
    }
}
