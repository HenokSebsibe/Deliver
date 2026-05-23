using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;

namespace FoodyExpress.Forms
{
    public partial class DeliveryDashboard : Form
    {
        private int deliveryPersonnelID;

        public DeliveryDashboard(int id)
        {
            deliveryPersonnelID = id;
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            LoadDeliveryData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "FoodyExpress - Delivery Dashboard";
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
                Text = "Delivery Dashboard",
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

            // Tab 1: Assigned Orders
            TabPage ordersTab = new TabPage("My Assigned Orders");
            ordersTab.BackColor = System.Drawing.Color.White;

            DataGridView ordersGrid = new DataGridView
            {
                Name = "ordersGrid",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            ordersTab.Controls.Add(ordersGrid);
            tabControl.TabPages.Add(ordersTab);

            // Tab 2: Update Status
            TabPage updateTab = new TabPage("Update Delivery");
            updateTab.BackColor = System.Drawing.Color.White;

            Panel updatePanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            Label orderIDLabel = new Label
            {
                Text = "Order ID:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };
            TextBox orderIDTextBox = new TextBox
            {
                Name = "orderIDTextBox",
                Location = new System.Drawing.Point(120, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            Label statusLabel = new Label
            {
                Text = "Status:",
                Location = new System.Drawing.Point(20, 70),
                AutoSize = true
            };
            ComboBox statusComboBox = new ComboBox
            {
                Name = "statusComboBox",
                Location = new System.Drawing.Point(120, 70),
                Size = new System.Drawing.Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusComboBox.Items.AddRange(new string[] { "Pending", "In Transit", "Delivered", "Cancelled" });
            statusComboBox.SelectedIndex = 0;

            Button updateButton = new Button
            {
                Text = "Update Status",
                Location = new System.Drawing.Point(120, 120),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White
            };
            updateButton.Click += UpdateStatus_Click;

            updatePanel.Controls.Add(orderIDLabel);
            updatePanel.Controls.Add(orderIDTextBox);
            updatePanel.Controls.Add(statusLabel);
            updatePanel.Controls.Add(statusComboBox);
            updatePanel.Controls.Add(updateButton);

            updateTab.Controls.Add(updatePanel);
            tabControl.TabPages.Add(updateTab);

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

        private void LoadDeliveryData()
        {
            // Load Assigned Orders
            DataGridView ordersGrid = (DataGridView)this.Controls["ordersGrid"];
            DataTable orders = Repository.GetDeliveryPersonnelOrders(deliveryPersonnelID);
            if (orders != null)
            {
                ordersGrid.DataSource = orders;
            }

            // Load Notifications
            ListBox notificationsListBox = (ListBox)this.Controls["notificationsListBox"];
            DataTable notifications = Repository.GetNotifications("DeliveryPersonnel", deliveryPersonnelID);
            if (notifications != null)
            {
                foreach (DataRow row in notifications.Rows)
                {
                    notificationsListBox.Items.Add(row["Message"].ToString());
                }
            }
        }

        private void UpdateStatus_Click(object sender, EventArgs e)
        {
            TextBox orderIDTextBox = (TextBox)this.Controls["orderIDTextBox"];
            ComboBox statusComboBox = (ComboBox)this.Controls["statusComboBox"];

            if (string.IsNullOrWhiteSpace(orderIDTextBox.Text))
            {
                MessageBox.Show("Please enter Order ID!");
                return;
            }

            int orderID = int.Parse(orderIDTextBox.Text);
            string status = statusComboBox.SelectedItem.ToString();

            if (Repository.UpdateOrderStatus(orderID, status))
            {
                MessageBox.Show("Status updated successfully!");
                LoadDeliveryData();
            }
            else
            {
                MessageBox.Show("Failed to update status!");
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
