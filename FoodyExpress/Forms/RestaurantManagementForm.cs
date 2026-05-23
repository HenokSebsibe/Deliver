using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class RestaurantManagementForm : Form
    {
        public RestaurantManagementForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1000, 600);
            LoadRestaurants();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Manage Restaurants";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Restaurant Management",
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
                Height = 120,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            Label nameLabel = new Label { Text = "Name:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox nameTextBox = new TextBox { Name = "nameTextBox", Location = new System.Drawing.Point(100, 10), Size = new System.Drawing.Size(200, 25) };

            Label phoneLabel = new Label { Text = "Phone:", Location = new System.Drawing.Point(320, 10), AutoSize = true };
            TextBox phoneTextBox = new TextBox { Name = "phoneTextBox", Location = new System.Drawing.Point(380, 10), Size = new System.Drawing.Size(150, 25) };

            Label addressLabel = new Label { Text = "Address:", Location = new System.Drawing.Point(10, 50), AutoSize = true };
            TextBox addressTextBox = new TextBox { Name = "addressTextBox", Location = new System.Drawing.Point(100, 50), Size = new System.Drawing.Size(200, 25) };

            Button addButton = new Button
            {
                Text = "Add Restaurant",
                Location = new System.Drawing.Point(550, 30),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White
            };
            addButton.Click += AddButton_Click;

            inputPanel.Controls.Add(nameLabel);
            inputPanel.Controls.Add(nameTextBox);
            inputPanel.Controls.Add(phoneLabel);
            inputPanel.Controls.Add(phoneTextBox);
            inputPanel.Controls.Add(addressLabel);
            inputPanel.Controls.Add(addressTextBox);
            inputPanel.Controls.Add(addButton);

            this.Controls.Add(inputPanel);

            // DataGridView
            DataGridView restaurantsGrid = new DataGridView
            {
                Name = "restaurantsGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Margin = new Padding(10)
            };

            DataGridViewButtonColumn deleteColumn = new DataGridViewButtonColumn
            {
                Text = "Delete",
                UseColumnTextForButtonValue = true
            };
            restaurantsGrid.Columns.Add(deleteColumn);
            restaurantsGrid.CellClick += RestaurantsGrid_CellClick;

            Panel gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(restaurantsGrid);

            this.Controls.Add(gridPanel);
            this.ResumeLayout(false);
        }

        private void LoadRestaurants()
        {
            DataGridView restaurantsGrid = (DataGridView)this.Controls["restaurantsGrid"];
            restaurantsGrid.DataSource = Repository.GetAllRestaurants();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string name = ((TextBox)this.Controls["nameTextBox"]).Text;
            string phone = ((TextBox)this.Controls["phoneTextBox"]).Text;
            string address = ((TextBox)this.Controls["addressTextBox"]).Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            Restaurant restaurant = new Restaurant
            {
                RestaurantName = name,
                Phone = phone,
                Address = address,
                Email = "restaurant@email.com",
                City = "City",
                IsActive = true
            };

            if (Repository.AddRestaurant(restaurant))
            {
                MessageBox.Show("Restaurant added successfully!");
                ((TextBox)this.Controls["nameTextBox"]).Clear();
                ((TextBox)this.Controls["phoneTextBox"]).Clear();
                ((TextBox)this.Controls["addressTextBox"]).Clear();
                LoadRestaurants();
            }
            else
            {
                MessageBox.Show("Failed to add restaurant!");
            }
        }

        private void RestaurantsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ((DataGridView)sender).Columns.Count - 1 && e.RowIndex >= 0)
            {
                int restaurantID = (int)((DataGridView)sender).Rows[e.RowIndex].Cells[0].Value;
                if (Repository.DeleteRestaurant(restaurantID))
                {
                    MessageBox.Show("Restaurant deleted successfully!");
                    LoadRestaurants();
                }
                else
                {
                    MessageBox.Show("Failed to delete restaurant!");
                }
            }
        }
    }
}
