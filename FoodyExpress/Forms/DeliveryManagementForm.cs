using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class DeliveryManagementForm : Form
    {
        public DeliveryManagementForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(1000, 600);
            LoadDeliveryPersonnel();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Manage Delivery Personnel";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Delivery Personnel Management",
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

            Label nameLabel = new Label { Text = "Name:", Location = new System.Drawing.Point(10, 10), AutoSize = true };
            TextBox nameTextBox = new TextBox { Name = "nameTextBox", Location = new System.Drawing.Point(100, 10), Size = new System.Drawing.Size(200, 25) };

            Label emailLabel = new Label { Text = "Email:", Location = new System.Drawing.Point(320, 10), AutoSize = true };
            TextBox emailTextBox = new TextBox { Name = "emailTextBox", Location = new System.Drawing.Point(380, 10), Size = new System.Drawing.Size(200, 25) };

            Label phoneLabel = new Label { Text = "Phone:", Location = new System.Drawing.Point(10, 50), AutoSize = true };
            TextBox phoneTextBox = new TextBox { Name = "phoneTextBox", Location = new System.Drawing.Point(100, 50), Size = new System.Drawing.Size(200, 25) };

            Label passwordLabel = new Label { Text = "Password:", Location = new System.Drawing.Point(320, 50), AutoSize = true };
            TextBox passwordTextBox = new TextBox { Name = "passwordTextBox", Location = new System.Drawing.Point(380, 50), Size = new System.Drawing.Size(200, 25), PasswordChar = '*' };

            Button addButton = new Button
            {
                Text = "Add Personnel",
                Location = new System.Drawing.Point(100, 90),
                Size = new System.Drawing.Size(150, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White
            };
            addButton.Click += AddButton_Click;

            inputPanel.Controls.Add(nameLabel);
            inputPanel.Controls.Add(nameTextBox);
            inputPanel.Controls.Add(emailLabel);
            inputPanel.Controls.Add(emailTextBox);
            inputPanel.Controls.Add(phoneLabel);
            inputPanel.Controls.Add(phoneTextBox);
            inputPanel.Controls.Add(passwordLabel);
            inputPanel.Controls.Add(passwordTextBox);
            inputPanel.Controls.Add(addButton);

            this.Controls.Add(inputPanel);

            // DataGridView
            DataGridView deliveryGrid = new DataGridView
            {
                Name = "deliveryGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                Margin = new Padding(10)
            };

            Panel gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(deliveryGrid);

            this.Controls.Add(gridPanel);
            this.ResumeLayout(false);
        }

        private void LoadDeliveryPersonnel()
        {
            DataGridView deliveryGrid = (DataGridView)this.Controls["deliveryGrid"];
            deliveryGrid.DataSource = Repository.GetAllDeliveryPersonnel();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string name = ((TextBox)this.Controls["nameTextBox"]).Text;
            string email = ((TextBox)this.Controls["emailTextBox"]).Text;
            string phone = ((TextBox)this.Controls["phoneTextBox"]).Text;
            string password = ((TextBox)this.Controls["passwordTextBox"]).Text;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            DeliveryPersonnel delivery = new DeliveryPersonnel
            {
                Name = name,
                Email = email,
                Phone = phone,
                Password = password,
                IsAvailable = true
            };

            if (Repository.AddDeliveryPersonnel(delivery))
            {
                MessageBox.Show("Delivery personnel added successfully!");
                ((TextBox)this.Controls["nameTextBox"]).Clear();
                ((TextBox)this.Controls["emailTextBox"]).Clear();
                ((TextBox)this.Controls["phoneTextBox"]).Clear();
                ((TextBox)this.Controls["passwordTextBox"]).Clear();
                LoadDeliveryPersonnel();
            }
            else
            {
                MessageBox.Show("Failed to add delivery personnel!");
            }
        }
    }
}
