using Car___Bike_Reselling.DAL;

namespace Car___Bike_Reselling.Forms.Common
{
    public partial class DatabaseTestForm : Form
    {
        public DatabaseTestForm()
        {
            InitializeComponent();
            Helpers.UiTheme.ApplyToForm(this);
            lblTarget.Text = DbHelper.GetConnectionTargetSummary();
        }

        private void btnTestConnection_Click(object? sender, EventArgs e)
        {
            btnTestConnection.Enabled = false;
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Text = "Testing connection...";
            txtDetails.Text = string.Empty;
            Application.DoEvents();

            try
            {
                bool success = DbHelper.TestConnection(out string dbName, out string message);

                if (success)
                {
                    lblStatus.ForeColor = Color.FromArgb(22, 163, 74);
                    lblStatus.Text = $"CONNECTED: {dbName}";
                    txtDetails.Text = message;
                    MessageBox.Show(
                        message,
                        "Database Connection Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                    lblStatus.Text = "CONNECTION FAILED";
                    txtDetails.Text = message;
                    MessageBox.Show(
                        message,
                        "Database Connection Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                lblTarget.Text = DbHelper.GetConnectionTargetSummary();
                btnTestConnection.Enabled = true;
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
