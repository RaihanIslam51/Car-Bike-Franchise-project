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
            Theme.ApplyTheme(this);
            LoadReport();
        }

        private void BuildUi()
        {
            Text = "Reports & CSV Export";
            Size = new Size(980, 600);

            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Text = "System Reports",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var filterCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(12, 10, 12, 8),
                Tag = "white"
            };

            cmbReport = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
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

            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-6) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };

            filterCard.Controls.Add(Theme.CreateFieldBlock("Report Type", cmbReport, 240));
            filterCard.Controls.Add(Theme.CreateFieldBlock("From Date", dtpFrom, 145));
            filterCard.Controls.Add(Theme.CreateFieldBlock("To Date", dtpTo, 145));

            var btnGenerate = new Button { Name = "btnGenerate", Tag = "primary", Text = "Generate", Size = new Size(130, 38), Margin = new Padding(0, 22, 10, 6) };
            var btnExport = new Button { Text = "Export CSV", Size = new Size(140, 38), Margin = new Padding(0, 22, 0, 6) };

            btnGenerate.Click += (_, _) => LoadReport();
            btnExport.Click += (_, _) => ExportCsv();
            filterCard.Controls.Add(btnGenerate);
            filterCard.Controls.Add(btnExport);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 12 };

            dgv = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(filterCard);
            Controls.Add(lblTitle);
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
