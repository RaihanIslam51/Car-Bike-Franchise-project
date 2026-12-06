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
        private FlowLayoutPanel menuStack = null!;
        private Panel contentPanel = null!;
        private Form? _activeForm;

        public MainContainer()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadDefaultHome();
        }

        private void BuildUi()
        {
            var user = Session.CurrentUser!;
            Text = $"Car & Bike Reselling Franchise Management System - {user.Role}";
            Size = new Size(1280, 760);
            MinimumSize = new Size(1024, 650);
            StartPosition = FormStartPosition.CenterScreen;

            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(16, 10, 16, 10),
                Tag = "header"
            };

            var rightActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Tag = "header"
            };

            var btnProfile = new Button { Name = "btnProfile", Text = "Profile", Size = new Size(100, 38), Margin = new Padding(0, 0, 10, 0) };
            var btnLogout = new Button { Name = "btnLogout", Tag = "primary", Text = "Logout", Size = new Size(100, 38), Margin = new Padding(0) };
            btnProfile.Click += (_, _) => { using var pf = new ProfileForm(); pf.ShowDialog(this); };
            btnLogout.Click += (_, _) => Close();
            rightActions.Controls.AddRange(new Control[] { btnProfile, btnLogout });

            var lblHeaderTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Car & Bike Reselling  |  {user.FullName} ({user.Role})",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            topBar.Controls.Add(lblHeaderTitle);
            topBar.Controls.Add(rightActions);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                Padding = new Padding(12, 16, 12, 16),
                AutoScroll = true,
                Tag = "white"
            };

            menuStack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Tag = "white"
            };
            sidebar.Controls.Add(menuStack);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16)
            };

            BuildRoleMenu(user.Role);

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
            Controls.Add(topBar);
        }

        private void BuildRoleMenu(string role)
        {
            if (role == "SuperAdmin")
            {
                AddMenuButton("Dashboard", () => OpenChild(new SADashboardForm()));
                AddMenuButton("Franchises", () => OpenChild(new FranchiseForm()));
                AddMenuButton("Franchise Admins", () => OpenChild(new AdminUserForm()));
                AddMenuButton("Vehicle Brands", () => OpenChild(new BrandForm()));
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("Orders & Reviews", () => OpenChild(new OrderManageForm()));
                AddMenuButton("Reports (CSV)", () => OpenChild(new ReportViewerForm()));
            }
            else if (role == "Admin")
            {
                AddMenuButton("Dashboard", () => OpenChild(new AdminDashboard()));
                AddMenuButton("Manage Vehicles", () => OpenChild(new VehicleForm()));
                AddMenuButton("Orders & Reviews", () => OpenChild(new OrderManageForm()));
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("Reports (CSV)", () => OpenChild(new ReportViewerForm()));
            }
            else
            {
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("My Cart", () => OpenChild(new CartForm()));
                AddMenuButton("My Orders", () => OpenChild(new MyOrdersForm()));
            }
        }

        private void AddMenuButton(string text, Action onClick)
        {
            var btn = new Button
            {
                Text = text,
                Tag = "sidebar",
                Size = new Size(214, 42),
                Margin = new Padding(0, 0, 0, 8)
            };
            btn.Click += (_, _) => onClick();
            menuStack.Controls.Add(btn);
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
