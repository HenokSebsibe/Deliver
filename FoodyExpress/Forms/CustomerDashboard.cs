using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;

namespace FoodyExpress.Forms
{
    public partial class CustomerDashboard : Form
    {
        private int customerID;

        public CustomerDashboard(int id)
        {
            customerID = id;
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            LoadCustomerData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "FoodyExpress - Customer Dashboard";
            this.Size = new System.Drawing.Size(1000, 600);
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title Panel
            Panel titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };

            Label titleLabel = new Label
            {
                Text = "Customer Dashboard",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Arial", 18, System.Drawing.FontStyle.Bold),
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

            // Tab Control
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10)
            };

            // Tab 1: Browse Restaurants
            TabPage restaurantsTab = new TabPage("Browse Restaurants");
            restaurantsTab.BackColor = System.Drawing.Color.White;
            
            DataGridView restaurantsGrid = new DataGridView
            {
                Name = "restaurantsGrid",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            restaurantsTab.Controls.Add(restaurantsGrid);
            tabControl.TabPages.Add(restaurantsTab);

            // Tab 2: Order History
            TabPage historyTab = new TabPage("My Orders");
            historyTab.BackColor = System.Drawing.Color.White;

            DataGridView ordersGrid = new DataGridView
            {
                Name = "ordersGrid",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            historyTab.Controls.Add(ordersGrid);
            tabControl.TabPages.Add(historyTab);

            // Tab 3: Notifications
            TabPage notificationsTab = new TabPage("Notifications");
            notificationsTab.BackColor = System.Drawing.Color.White;

            ListBox notificationsListBox = new ListBox
            {
                Name = "notificationsListBox",
                Dock = DockStyle.Fill
            };
            notificationsTab.Controls.Add(notificationsListBox);
            tabControl.TabPages.Add(notificationsTab);

            this.Controls.Add(tabControl);
            this.ResumeLayout(false);
        }

        private void LoadCustomerData()
        {
            // Load Restaurants
            DataGridView restaurantsGrid = (DataGridView)this.Controls["restaurantsGrid"];
            DataTable restaurants = Repository.GetAllRestaurants();
            if (restaurants != null)
            {
                restaurantsGrid.DataSource = restaurants;
            }

            // Load Orders
            DataGridView ordersGrid = (DataGridView)this.Controls["ordersGrid"];
            DataTable orders = Repository.GetCustomerOrders(customerID);
            if (orders != null)
            {
                ordersGrid.DataSource = orders;
            }

            // Load Notifications
            ListBox notificationsListBox = (ListBox)this.Controls["notificationsListBox"];
            DataTable notifications = Repository.GetNotifications("Customer", customerID);
            if (notifications != null)
            {
                foreach (DataRow row in notifications.Rows)
                {
                    notificationsListBox.Items.Add(row["Message"].ToString());
                }
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
