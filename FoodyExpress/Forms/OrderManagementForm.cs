using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;

namespace FoodyExpress.Forms
{
    public partial class OrderManagementForm : Form
    {
        public OrderManagementForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1000, 600);
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Manage Orders";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Order Management",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            // Control Panel
            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            Label orderIDLabel = new Label { Text = "Order ID:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox orderIDTextBox = new TextBox { Name = "orderIDTextBox", Location = new System.Drawing.Point(80, 10), Size = new System.Drawing.Size(150, 25) };

            Label statusLabel = new Label { Text = "Status:", Location = new System.Drawing.Point(250, 10), AutoSize = true };
            ComboBox statusComboBox = new ComboBox
            {
                Name = "statusComboBox",
                Location = new System.Drawing.Point(310, 10),
                Size = new System.Drawing.Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusComboBox.Items.AddRange(new string[] { "Pending", "Assigned", "In Transit", "Delivered", "Cancelled" });
            statusComboBox.SelectedIndex = 0;

            Button updateButton = new Button
            {
                Text = "Update Status",
                Location = new System.Drawing.Point(480, 10),
                Size = new System.Drawing.Size(120, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White
            };
            updateButton.Click += UpdateButton_Click;

            Button refreshButton = new Button
            {
                Text = "Refresh",
                Location = new System.Drawing.Point(610, 10),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White
            };
            refreshButton.Click += (s, e) => LoadOrders();

            controlPanel.Controls.Add(orderIDLabel);
            controlPanel.Controls.Add(orderIDTextBox);
            controlPanel.Controls.Add(statusLabel);
            controlPanel.Controls.Add(statusComboBox);
            controlPanel.Controls.Add(updateButton);
            controlPanel.Controls.Add(refreshButton);

            this.Controls.Add(controlPanel);

            // DataGridView
            DataGridView ordersGrid = new DataGridView
            {
                Name = "ordersGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                Margin = new Padding(10)
            };

            Panel gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(ordersGrid);

            this.Controls.Add(gridPanel);
            this.ResumeLayout(false);
        }

        private void LoadOrders()
        {
            DataGridView ordersGrid = (DataGridView)this.Controls["ordersGrid"];
            ordersGrid.DataSource = Repository.GetAllOrders();
        }

        private void UpdateButton_Click(object sender, EventArgs e)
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
                MessageBox.Show("Order status updated successfully!");
                LoadOrders();
            }
            else
            {
                MessageBox.Show("Failed to update order!");
            }
        }
    }
}
