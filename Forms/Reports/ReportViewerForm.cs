using System.Data;
using System.Text;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Reports
{
    public class ReportViewerForm : Form
    {
        private readonly ReportService _service = new();
        private ComboBox cmbReport = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private DataGridView dgv = null!;

        public ReportViewerForm()
        {
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadReport();
        }

        private void BuildUi()
        {
            Text = "Reports & CSV Export";
            Size = new Size(980, 580);

            var lblTitle = new Label { Text = "System Reports", Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };

            cmbReport = new ComboBox { Location = new Point(16, 52), Size = new Size(240, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReport.Items.AddRange(new object[]
            {
                "Sales Report",
                "Inventory Report",
                "Order Report",
                "Customer Report",
                "Review Report"
            });
            if (Session.CurrentUser?.Role == "SuperAdmin")
                cmbReport.Items.Add("Franchise Performance Report");
            cmbReport.SelectedIndex = 0;

            dtpFrom = new DateTimePicker { Location = new Point(270, 52), Size = new Size(150, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-6) };
            dtpTo = new DateTimePicker { Location = new Point(432, 52), Size = new Size(150, 26), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };

            var btnGenerate = new Button { Text = "Generate", Size = new Size(110, 30), Location = new Point(596, 50) };
            var btnExport = new Button { Text = "Export CSV", Size = new Size(120, 30), Location = new Point(718, 50) };

            btnGenerate.Click += (_, _) => LoadReport();
            btnExport.Click += (_, _) => ExportCsv();

            dgv = new DataGridView { Location = new Point(16, 94), Size = new Size(948, 440) };
            Controls.AddRange(new Control[] { lblTitle, cmbReport, dtpFrom, dtpTo, btnGenerate, btnExport, dgv });
        }

        private void LoadReport()
        {
            try
            {
                string reportType = cmbReport.SelectedItem?.ToString() ?? "Sales Report";
                dgv.DataSource = _service.GetReport(reportType, dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1).AddSeconds(-1));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportCsv()
        {
            if (dgv.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"{cmbReport.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName))));
            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray.Select(v => EscapeCsv(v?.ToString() ?? ""))));
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
