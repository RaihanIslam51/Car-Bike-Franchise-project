using Car___Bike_Reselling.Forms.Admin;
using Car___Bike_Reselling.Forms.Customer;
using Car___Bike_Reselling.Forms.Reports;
using Car___Bike_Reselling.Forms.SuperAdmin;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class MainContainer : Form
    {
        private Panel sidebar = null!;
        private Panel contentPanel = null!;
        private Form? _activeForm;

        public MainContainer()
        {
            BuildUi();
            LoadDefaultHome();
        }

        private void BuildUi()
        {
            var user = Session.CurrentUser!;
            Text = $"Car & Bike Reselling Franchise Management System - {user.Role}";
            Size = new Size(1240, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.BackgroundColor;
            ForeColor = UiTheme.TextColor;

            var topBar = new Panel { Dock = DockStyle.Top, Height = 54, Tag = "header" };
            topBar.Controls.Add(new Label
            {
                Text = $"Car & Bike Reselling  |  {user.FullName} ({user.Role})",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 15)
            });

            var btnProfile = new Button { Text = "Profile", Size = new Size(90, 32), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1020, 11) };
            var btnLogout = new Button { Text = "Logout", Size = new Size(90, 32), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(1120, 11) };
            btnProfile.Click += (_, _) => { using var pf = new ProfileForm(); pf.ShowDialog(this); };
            btnLogout.Click += (_, _) => Close();
            topBar.Controls.Add(btnProfile);
            topBar.Controls.Add(btnLogout);
            UiTheme.StyleHeaderPanel(topBar);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 210,
                BackColor = UiTheme.BackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.BackgroundColor
            };

            BuildRoleMenu(user.Role);

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
            Controls.Add(topBar);
        }

        private void BuildRoleMenu(string role)
        {
            int y = 16;
            if (role == "SuperAdmin")
            {
                AddMenuButton("Dashboard", ref y, () => OpenChild(new SADashboardForm()));
                AddMenuButton("Franchises", ref y, () => OpenChild(new FranchiseForm()));
                AddMenuButton("Franchise Admins", ref y, () => OpenChild(new AdminUserForm()));
                AddMenuButton("Vehicle Brands", ref y, () => OpenChild(new BrandForm()));
                AddMenuButton("Browse Vehicles", ref y, () => OpenChild(new BrowseForm()));
                AddMenuButton("Orders & Reviews", ref y, () => OpenChild(new OrderManageForm()));
                AddMenuButton("Reports (CSV)", ref y, () => OpenChild(new ReportViewerForm()));
            }
            else if (role == "Admin")
            {
                AddMenuButton("Dashboard", ref y, () => OpenChild(new AdminDashboard()));
                AddMenuButton("Manage Vehicles", ref y, () => OpenChild(new VehicleForm()));
                AddMenuButton("Orders & Reviews", ref y, () => OpenChild(new OrderManageForm()));
                AddMenuButton("Browse Vehicles", ref y, () => OpenChild(new BrowseForm()));
                AddMenuButton("Reports (CSV)", ref y, () => OpenChild(new ReportViewerForm()));
            }
            else
            {
                AddMenuButton("Browse Vehicles", ref y, () => OpenChild(new BrowseForm()));
                AddMenuButton("My Cart", ref y, () => OpenChild(new CartForm()));
                AddMenuButton("My Orders", ref y, () => OpenChild(new MyOrdersForm()));
            }
        }

        private void AddMenuButton(string text, ref int y, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(12, y),
                Size = new Size(184, 38),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            UiTheme.StyleButton(btn);
            btn.Click += (_, _) => onClick();
            sidebar.Controls.Add(btn);
            y += 46;
        }

        private void LoadDefaultHome()
        {
            string role = Session.CurrentUser?.Role ?? "Customer";
            if (role == "SuperAdmin")
                OpenChild(new SADashboardForm());
            else if (role == "Admin")
                OpenChild(new AdminDashboard());
            else
                OpenChild(new BrowseForm());
        }

        private void OpenChild(Form child)
        {
            _activeForm?.Close();
            _activeForm?.Dispose();
            _activeForm = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(child);
            child.Show();
        }
    }
}
