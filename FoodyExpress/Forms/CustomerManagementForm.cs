using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class CustomerManagementForm : Form
    {
        public CustomerManagementForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(900, 600);
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Manage Customers";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Customer Management",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            // DataGridView
            DataGridView customersGrid = new DataGridView
            {
                Name = "customersGrid",
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Margin = new Padding(10)
            };

            DataGridViewButtonColumn deleteColumn = new DataGridViewButtonColumn
            {
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                HeaderText = "Action"
            };
            customersGrid.Columns.Add(deleteColumn);
            customersGrid.CellClick += CustomersGrid_CellClick;

            Panel gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(customersGrid);

            this.Controls.Add(gridPanel);
            this.ResumeLayout(false);
        }

        private void LoadCustomers()
        {
            DataGridView customersGrid = (DataGridView)this.Controls["customersGrid"];
            customersGrid.DataSource = Repository.GetAllCustomers();
        }

        private void CustomersGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ((DataGridView)sender).Columns.Count - 1 && e.RowIndex >= 0)
            {
                int customerID = (int)((DataGridView)sender).Rows[e.RowIndex].Cells[0].Value;
                if (Repository.DeleteCustomer(customerID))
                {
                    MessageBox.Show("Customer deleted successfully!");
                    LoadCustomers();
                }
                else
                {
                    MessageBox.Show("Failed to delete customer!");
                }
            }
        }
    }
}
