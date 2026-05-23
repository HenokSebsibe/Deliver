using System;
using System.Windows.Forms;
using FoodyExpress.Data;

namespace FoodyExpress.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "FoodyExpress - Login";
            this.Size = new System.Drawing.Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title Label
            Label titleLabel = new Label
            {
                Text = "FoodyExpress",
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 24, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            // Role Label
            Label roleLabel = new Label
            {
                Text = "Login As:",
                Location = new System.Drawing.Point(20, 80),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(roleLabel);

            // Role ComboBox
            ComboBox roleComboBox = new ComboBox
            {
                Name = "roleComboBox",
                Location = new System.Drawing.Point(120, 77),
                Size = new System.Drawing.Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            roleComboBox.Items.AddRange(new string[] { "Customer", "Admin", "Delivery Personnel" });
            roleComboBox.SelectedIndex = 0;
            this.Controls.Add(roleComboBox);

            // Email Label
            Label emailLabel = new Label
            {
                Text = "Email/Username:",
                Location = new System.Drawing.Point(20, 120),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(emailLabel);

            // Email TextBox
            TextBox emailTextBox = new TextBox
            {
                Name = "emailTextBox",
                Location = new System.Drawing.Point(120, 117),
                Size = new System.Drawing.Size(250, 25),
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(emailTextBox);

            // Password Label
            Label passwordLabel = new Label
            {
                Text = "Password:",
                Location = new System.Drawing.Point(20, 160),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(passwordLabel);

            // Password TextBox
            TextBox passwordTextBox = new TextBox
            {
                Name = "passwordTextBox",
                Location = new System.Drawing.Point(120, 157),
                Size = new System.Drawing.Size(250, 25),
                PasswordChar = '*',
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(passwordTextBox);

            // Login Button
            Button loginButton = new Button
            {
                Text = "Login",
                Location = new System.Drawing.Point(120, 210),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            loginButton.Click += LoginButton_Click;
            this.Controls.Add(loginButton);

            // Register Button
            Button registerButton = new Button
            {
                Text = "Register",
                Location = new System.Drawing.Point(230, 210),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            registerButton.Click += RegisterButton_Click;
            this.Controls.Add(registerButton);

            // Error Label
            Label errorLabel = new Label
            {
                Name = "errorLabel",
                Location = new System.Drawing.Point(20, 250),
                Size = new System.Drawing.Size(360, 25),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                ForeColor = System.Drawing.Color.Red,
                Font = new System.Drawing.Font("Arial", 9)
            };
            this.Controls.Add(errorLabel);

            this.ResumeLayout(false);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string role = ((ComboBox)this.Controls["roleComboBox"]).SelectedItem.ToString();
            string email = ((TextBox)this.Controls["emailTextBox"]).Text;
            string password = ((TextBox)this.Controls["passwordTextBox"]).Text;
            Label errorLabel = (Label)this.Controls["errorLabel"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                errorLabel.Text = "Please enter email and password!";
                return;
            }

            bool loginSuccess = false;

            if (role == "Admin")
            {
                loginSuccess = Repository.AdminLogin(email, password);
                if (loginSuccess)
                {
                    AdminDashboard adminForm = new AdminDashboard();
                    adminForm.Show();
                    this.Hide();
                }
                else
                    errorLabel.Text = "Invalid admin credentials!";
            }
            else if (role == "Customer")
            {
                loginSuccess = Repository.CustomerLogin(email, password);
                if (loginSuccess)
                {
                    int customerID = Repository.GetCustomerIDByEmail(email);
                    CustomerDashboard customerForm = new CustomerDashboard(customerID);
                    customerForm.Show();
                    this.Hide();
                }
                else
                    errorLabel.Text = "Invalid customer credentials!";
            }
            else if (role == "Delivery Personnel")
            {
                loginSuccess = Repository.DeliveryLogin(email, password);
                if (loginSuccess)
                {
                    int deliveryID = Repository.GetDeliveryPersonnelIDByEmail(email);
                    DeliveryDashboard deliveryForm = new DeliveryDashboard(deliveryID);
                    deliveryForm.Show();
                    this.Hide();
                }
                else
                    errorLabel.Text = "Invalid delivery credentials!";
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}
