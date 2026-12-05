using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class ReviewForm : Form
    {
        private readonly ReviewService _service = new();
        private readonly int _vehicleId;
        private readonly string _vehicleName;
        private NumericUpDown numRating = null!;
        private TextBox txtComment = null!;
        private int? _existingReviewId;

        public ReviewForm(int vehicleId, string vehicleName)
        {
            _vehicleId = vehicleId;
            _vehicleName = vehicleName;
            BuildUi();
            UiTheme.ApplyToForm(this);
            LoadExisting();
        }

        private void BuildUi()
        {
            Text = "Vehicle Review";
            Size = new Size(460, 340);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 52, Tag = "header" };
            header.Controls.Add(new Label { Text = $"Review: {_vehicleName}", Font = new Font("Segoe UI", 12F, FontStyle.Bold), AutoSize = true, Location = new Point(16, 14) });

            var lblRate = new Label { Text = "Rating (1 to 5 Stars)", AutoSize = true, Location = new Point(20, 70) };
            numRating = new NumericUpDown { Location = new Point(20, 92), Size = new Size(100, 26), Minimum = 1, Maximum = 5, Value = 5 };

            var lblComm = new Label { Text = "Comment (optional, max 500 chars)", AutoSize = true, Location = new Point(20, 130) };
            txtComment = new TextBox { Location = new Point(20, 152), Size = new Size(400, 88), Multiline = true, MaxLength = 500 };

            var btnSubmit = new Button { Text = "Submit Review", Size = new Size(140, 34), Location = new Point(20, 254) };
            var btnDelete = new Button { Text = "Delete Review", Size = new Size(130, 34), Location = new Point(170, 254) };
            var btnClose = new Button { Text = "Close", Size = new Size(100, 34), Location = new Point(320, 254) };

            btnSubmit.Click += (_, _) =>
            {
                try
                {
                    _service.SaveReview(_vehicleId, (byte)numRating.Value, txtComment.Text);
                    MessageBox.Show("Review saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnDelete.Click += (_, _) =>
            {
                if (!_existingReviewId.HasValue) return;
                _service.DeleteMyReview(_existingReviewId.Value);
                MessageBox.Show("Review deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            };

            btnClose.Click += (_, _) => Close();
            Controls.AddRange(new Control[] { header, lblRate, numRating, lblComm, txtComment, btnSubmit, btnDelete, btnClose });
        }

        private void LoadExisting()
        {
            DataRow? r = _service.GetMyReview(_vehicleId);
            if (r == null) return;
            _existingReviewId = Convert.ToInt32(r["ReviewId"]);
            numRating.Value = Convert.ToByte(r["Rating"]);
            txtComment.Text = r["Comment"] == DBNull.Value ? "" : r["Comment"].ToString();
        }
    }
}
