using System;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "FoodyExpress - Register";
            this.Size = new System.Drawing.Size(450, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title Label
            Label titleLabel = new Label
            {
                Text = "Register New Account",
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 18, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            int yPos = 65;
            int spacing = 45;

            // Full Name
            Label nameLabel = new Label { Text = "Full Name:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox nameTextBox = new TextBox { Name = "nameTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25) };
            this.Controls.Add(nameLabel);
            this.Controls.Add(nameTextBox);
            yPos += spacing;

            // Email
            Label emailLabel = new Label { Text = "Email:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox emailTextBox = new TextBox { Name = "emailTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25) };
            this.Controls.Add(emailLabel);
            this.Controls.Add(emailTextBox);
            yPos += spacing;

            // Phone
            Label phoneLabel = new Label { Text = "Phone:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox phoneTextBox = new TextBox { Name = "phoneTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25) };
            this.Controls.Add(phoneLabel);
            this.Controls.Add(phoneTextBox);
            yPos += spacing;

            // Address
            Label addressLabel = new Label { Text = "Address:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox addressTextBox = new TextBox { Name = "addressTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25) };
            this.Controls.Add(addressLabel);
            this.Controls.Add(addressTextBox);
            yPos += spacing;

            // Password
            Label passwordLabel = new Label { Text = "Password:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox passwordTextBox = new TextBox { Name = "passwordTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25), PasswordChar = '*' };
            this.Controls.Add(passwordLabel);
            this.Controls.Add(passwordTextBox);
            yPos += spacing;

            // Confirm Password
            Label confirmLabel = new Label { Text = "Confirm Password:", Location = new System.Drawing.Point(20, yPos), AutoSize = true };
            TextBox confirmTextBox = new TextBox { Name = "confirmTextBox", Location = new System.Drawing.Point(150, yPos), Size = new System.Drawing.Size(250, 25), PasswordChar = '*' };
            this.Controls.Add(confirmLabel);
            this.Controls.Add(confirmTextBox);
            yPos += spacing;

            // Register Button
            Button registerButton = new Button
            {
                Text = "Register",
                Location = new System.Drawing.Point(150, yPos),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold)
            };
            registerButton.Click += RegisterButton_Click;
            this.Controls.Add(registerButton);

            // Back Button
            Button backButton = new Button
            {
                Text = "Back",
                Location = new System.Drawing.Point(260, yPos),
                Size = new System.Drawing.Size(100, 35),
                BackColor = System.Drawing.Color.Gray,
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold)
            };
            backButton.Click += BackButton_Click;
            this.Controls.Add(backButton);
            yPos += 50;

            // Message Label
            Label messageLabel = new Label
            {
                Name = "messageLabel",
                Location = new System.Drawing.Point(20, yPos),
                Size = new System.Drawing.Size(400, 40),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                ForeColor = System.Drawing.Color.Green,
                Font = new System.Drawing.Font("Arial", 9)
            };
            this.Controls.Add(messageLabel);

            this.ResumeLayout(false);
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            string name = ((TextBox)this.Controls["nameTextBox"]).Text;
            string email = ((TextBox)this.Controls["emailTextBox"]).Text;
            string phone = ((TextBox)this.Controls["phoneTextBox"]).Text;
            string address = ((TextBox)this.Controls["addressTextBox"]).Text;
            string password = ((TextBox)this.Controls["passwordTextBox"]).Text;
            string confirm = ((TextBox)this.Controls["confirmTextBox"]).Text;
            Label messageLabel = (Label)this.Controls["messageLabel"];

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                messageLabel.Text = "Please fill all fields!";
                messageLabel.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (password != confirm)
            {
                messageLabel.Text = "Passwords do not match!";
                messageLabel.ForeColor = System.Drawing.Color.Red;
                return;
            }

            Customer customer = new Customer
            {
                Name = name,
                Email = email,
                Phone = phone,
                Address = address,
                Password = password,
                IsActive = true
            };

            if (Repository.RegisterCustomer(customer))
            {
                messageLabel.Text = "Registration successful! Redirecting...";
                messageLabel.ForeColor = System.Drawing.Color.Green;
                System.Threading.Thread.Sleep(1500);
                
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
            else
            {
                messageLabel.Text = "Registration failed! Email may already exist.";
                messageLabel.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
