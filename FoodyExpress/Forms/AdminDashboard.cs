using System;
using System.Windows.Forms;

namespace FoodyExpress.Forms
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "FoodyExpress - Admin Dashboard";
            this.Size = new System.Drawing.Size(1000, 600);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title Panel
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };

            Label titleLabel = new Label
            {
                Text = "Admin Dashboard - FoodyExpress",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Margin = new Padding(20, 0, 0, 0)
            };
            titlePanel.Controls.Add(titleLabel);

            Button logoutBtn = new Button
            {
                Text = "Logout",
                Dock = DockStyle.Right,
                Width = 100,
                Font = new System.Drawing.Font("Arial", 10),
                BackColor = System.Drawing.Color.FromArgb(192, 0, 0),
                ForeColor = System.Drawing.Color.White
            };
            logoutBtn.Click += LogoutBtn_Click;
            titlePanel.Controls.Add(logoutBtn);

            this.Controls.Add(titlePanel);

            // Content Panel
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Buttons Grid
            Button[] buttons = new Button[]
            {
                CreateButton("👥 Manage Customers", 0, 0, ManageCustomers_Click),
                CreateButton("🏪 Manage Restaurants", 1, 0, ManageRestaurants_Click),
                CreateButton("📋 Manage Orders", 0, 1, ManageOrders_Click),
                CreateButton("🚚 Manage Delivery", 1, 1, ManageDelivery_Click),
                CreateButton("🍽️ Manage Menu Items", 0, 2, ManageMenuItems_Click),
                CreateButton("🔔 Send Notifications", 1, 2, SendNotifications_Click),
                CreateButton("📊 View Dashboard", 0, 3, ViewDashboard_Click),
                CreateButton("📸 View Reports", 1, 3, ViewReports_Click)
            };

            foreach (Button btn in buttons)
            {
                contentPanel.Controls.Add(btn);
            }

            this.Controls.Add(contentPanel);
            this.ResumeLayout(false);
        }

        private Button CreateButton(string text, int col, int row, EventHandler clickEvent)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new System.Drawing.Point(col * 320 + 20, row * 110 + 20),
                Size = new System.Drawing.Size(300, 100),
                Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold),
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White,
                Cursor = Cursors.Hand
            };
            btn.Click += clickEvent;
            return btn;
        }

        private void ManageCustomers_Click(object sender, EventArgs e)
        {
            CustomerManagementForm form = new CustomerManagementForm();
            form.Show();
        }

        private void ManageRestaurants_Click(object sender, EventArgs e)
        {
            RestaurantManagementForm form = new RestaurantManagementForm();
            form.Show();
        }

        private void ManageOrders_Click(object sender, EventArgs e)
        {
            OrderManagementForm form = new OrderManagementForm();
            form.Show();
        }

        private void ManageDelivery_Click(object sender, EventArgs e)
        {
            DeliveryManagementForm form = new DeliveryManagementForm();
            form.Show();
        }

        private void ManageMenuItems_Click(object sender, EventArgs e)
        {
            MenuItemForm form = new MenuItemForm();
            form.Show();
        }

        private void SendNotifications_Click(object sender, EventArgs e)
        {
            NotificationForm form = new NotificationForm();
            form.Show();
        }

        private void ViewDashboard_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dashboard analytics coming soon!", "Info");
        }

        private void ViewReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports feature coming soon!", "Info");
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
