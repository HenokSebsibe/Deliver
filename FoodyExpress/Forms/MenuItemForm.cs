using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class MenuItemForm : Form
    {
        public MenuItemForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1000, 600);
            LoadMenuItems();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Manage Menu Items";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Menu Item Management",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            // Input Panel
            Panel inputPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            Label restaurantLabel = new Label { Text = "Restaurant ID:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox restaurantTextBox = new TextBox { Name = "restaurantTextBox", Location = new System.Drawing.Point(120, 10), Size = new System.Drawing.Size(150, 25) };

            Label itemNameLabel = new Label { Text = "Item Name:", Location = new System.Drawing.Point(290, 10), AutoSize = true };
            TextBox itemNameTextBox = new TextBox { Name = "itemNameTextBox", Location = new System.Drawing.Point(380, 10), Size = new System.Drawing.Size(150, 25) };

            Label priceLabel = new Label { Text = "Price:", Location = new System.Drawing.Point(550, 10), AutoSize = true };
            TextBox priceTextBox = new TextBox { Name = "priceTextBox", Location = new System.Drawing.Point(600, 10), Size = new System.Drawing.Size(100, 25) };

            Label descriptionLabel = new Label { Text = "Description:", Location = new System.Drawing.Point(10, 50), AutoSize = true };
            TextBox descriptionTextBox = new TextBox { Name = "descriptionTextBox", Location = new System.Drawing.Point(120, 50), Size = new System.Drawing.Size(530, 25) };

            Button addButton = new Button
            {
                Text = "Add Item",
                Location = new System.Drawing.Point(120, 90),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White
            };
            addButton.Click += AddButton_Click;

            inputPanel.Controls.Add(restaurantLabel);
            inputPanel.Controls.Add(restaurantTextBox);
            inputPanel.Controls.Add(itemNameLabel);
            inputPanel.Controls.Add(itemNameTextBox);
            inputPanel.Controls.Add(priceLabel);
            inputPanel.Controls.Add(priceTextBox);
            inputPanel.Controls.Add(descriptionLabel);
            inputPanel.Controls.Add(descriptionTextBox);
            inputPanel.Controls.Add(addButton);

            this.Controls.Add(inputPanel);

            // DataGridView
            DataGridView menuGrid = new DataGridView
            {
                Name = "menuGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                Margin = new Padding(10)
            };

            Panel gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(menuGrid);

            this.Controls.Add(gridPanel);
            this.ResumeLayout(false);
        }

        private void LoadMenuItems()
        {
            DataGridView menuGrid = (DataGridView)this.Controls["menuGrid"];
            string query = "SELECT * FROM MenuItem WHERE IsAvailable=1";
            menuGrid.DataSource = DatabaseConnection.ExecuteQuery(query);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string restaurantIDStr = ((TextBox)this.Controls["restaurantTextBox"]).Text;
            string itemName = ((TextBox)this.Controls["itemNameTextBox"]).Text;
            string priceStr = ((TextBox)this.Controls["priceTextBox"]).Text;
            string description = ((TextBox)this.Controls["descriptionTextBox"]).Text;

            if (string.IsNullOrWhiteSpace(restaurantIDStr) || string.IsNullOrWhiteSpace(itemName) || 
                string.IsNullOrWhiteSpace(priceStr) || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            int restaurantID = int.Parse(restaurantIDStr);
            decimal price = decimal.Parse(priceStr);

            MenuItem item = new MenuItem
            {
                RestaurantID = restaurantID,
                ItemName = itemName,
                Price = price,
                Description = description,
                IsAvailable = true
            };

            if (Repository.AddMenuItem(item))
            {
                MessageBox.Show("Menu item added successfully!");
                ((TextBox)this.Controls["restaurantTextBox"]).Clear();
                ((TextBox)this.Controls["itemNameTextBox"]).Clear();
                ((TextBox)this.Controls["priceTextBox"]).Clear();
                ((TextBox)this.Controls["descriptionTextBox"]).Clear();
                LoadMenuItems();
            }
            else
            {
                MessageBox.Show("Failed to add menu item!");
            }
        }
    }
}
