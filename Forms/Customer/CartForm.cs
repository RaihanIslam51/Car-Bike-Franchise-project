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
            UiTheme.ApplyToForm(this);
            LoadCart();
        }

        private void BuildUi()
        {
            Text = "My Shopping Cart";
            Size = new Size(880, 520);

            var lblTitle = new Label { Text = "My Cart", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };
            dgv = new DataGridView { Location = new Point(16, 52), Size = new Size(832, 355) };

            lblTotal = new Label { Text = "Total: 0 BDT", Font = new Font("Segoe UI", 12F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 426) };

            var btnRemove = new Button { Text = "Remove Selected", Size = new Size(150, 36), Location = new Point(510, 420) };
            var btnCheckout = new Button { Text = "Proceed to Checkout", Size = new Size(175, 36), Location = new Point(673, 420) };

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

            Controls.AddRange(new Control[] { lblTitle, dgv, lblTotal, btnRemove, btnCheckout });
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
