using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class CheckoutForm : Form
    {
        private readonly CartService _cartService = new();
        private readonly OrderService _orderService = new();
        private TextBox txtAddress = null!;
        private RadioButton rbCod = null!, rbBank = null!, rbCard = null!, rbBkash = null!, rbNagad = null!;

        public CheckoutForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
        }

        private void BuildUi()
        {
            Text = "Checkout";
            Size = new Size(520, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 54, Tag = "header" };
            header.Controls.Add(new Label { Text = "Checkout & Payment", Font = new Font("Segoe UI", 13F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 14) });

            DataTable dt = _cartService.GetMyCart();
            decimal total = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["Price"]));
            var lblSummary = new Label
            {
                Text = $"Items in Cart: {dt.Rows.Count}   |   Total Payable: {total:N0} BDT",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 70)
            };

            var lblAddr = new Label { Text = "Delivery / Shipping Address", AutoSize = true, Location = new Point(20, 106) };
            txtAddress = new TextBox { Location = new Point(20, 128), Size = new Size(460, 56), Multiline = true };

            var lblPay = new Label { Text = "Payment Method", AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(20, 198) };
            rbCod = new RadioButton { Text = "Cash on Delivery (COD)", Location = new Point(20, 224), AutoSize = true, Checked = true };
            rbBank = new RadioButton { Text = "Bank Transfer", Location = new Point(220, 224), AutoSize = true };
            rbCard = new RadioButton { Text = "Card (Simulated)", Location = new Point(20, 252), AutoSize = true };
            rbBkash = new RadioButton { Text = "bKash (Simulated)", Location = new Point(220, 252), AutoSize = true };
            rbNagad = new RadioButton { Text = "Nagad (Simulated)", Location = new Point(20, 280), AutoSize = true };

            var btnPlace = new Button { Text = "Place Order", Size = new Size(160, 38), Location = new Point(20, 314) };
            var btnCancel = new Button { Text = "Cancel", Size = new Size(110, 38), Location = new Point(370, 314) };

            btnPlace.Click += (_, _) => PlaceOrder(total);
            btnCancel.Click += (_, _) => Close();

            Controls.AddRange(new Control[]
            {
                header, lblSummary, lblAddr, txtAddress, lblPay,
                rbCod, rbBank, rbCard, rbBkash, rbNagad, btnPlace, btnCancel
            });
        }

        private void PlaceOrder(decimal total)
        {
            string method = rbBank.Checked ? "BankTransfer"
                : rbCard.Checked ? "Card"
                : rbBkash.Checked ? "bKash"
                : rbNagad.Checked ? "Nagad"
                : "COD";

            try
            {
                List<int> orderIds = _orderService.CheckoutAllCartFranchises(txtAddress.Text, method);
                string invoice = $"Order(s) Confirmed: #{string.Join(", #", orderIds)}\n" +
                                 $"Customer: {Session.CurrentUser?.FullName}\n" +
                                 $"Payment Method: {method}\n" +
                                 $"Total Amount: {total:N0} BDT\n" +
                                 $"Shipping Address: {txtAddress.Text.Trim()}";

                MessageBox.Show(invoice, "Order Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Checkout Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
