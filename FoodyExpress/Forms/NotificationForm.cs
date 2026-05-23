using System;
using System.Data;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Models;

namespace FoodyExpress.Forms
{
    public partial class NotificationForm : Form
    {
        public NotificationForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(700, 500);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Send Notifications";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            // Title
            Label titleLabel = new Label
            {
                Text = "Send Notifications",
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(0, 61, 122)
            };
            this.Controls.Add(titleLabel);

            // Form Panel
            Panel formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            Label recipientTypeLabel = new Label
            {
                Text = "Recipient Type:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 11)
            };
            ComboBox recipientComboBox = new ComboBox
            {
                Name = "recipientComboBox",
                Location = new System.Drawing.Point(180, 20),
                Size = new System.Drawing.Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            recipientComboBox.Items.AddRange(new string[] { "Customer", "DeliveryPersonnel", "Admin" });
            recipientComboBox.SelectedIndex = 0;

            Label recipientIDLabel = new Label
            {
                Text = "Recipient ID:",
                Location = new System.Drawing.Point(20, 70),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 11)
            };
            TextBox recipientIDTextBox = new TextBox
            {
                Name = "recipientIDTextBox",
                Location = new System.Drawing.Point(180, 70),
                Size = new System.Drawing.Size(250, 25)
            };

            Label messageLabel = new Label
            {
                Text = "Message:",
                Location = new System.Drawing.Point(20, 120),
                AutoSize = true,
                Font = new System.Drawing.Font("Arial", 11)
            };
            TextBox messageTextBox = new TextBox
            {
                Name = "messageTextBox",
                Location = new System.Drawing.Point(20, 150),
                Size = new System.Drawing.Size(500, 150),
                Multiline = true,
                Font = new System.Drawing.Font("Arial", 10)
            };

            Button sendButton = new Button
            {
                Text = "Send Notification",
                Location = new System.Drawing.Point(180, 320),
                Size = new System.Drawing.Size(150, 40),
                BackColor = System.Drawing.Color.FromArgb(0, 122, 204),
                ForeColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold)
            };
            sendButton.Click += SendButton_Click;

            Label statusLabel = new Label
            {
                Name = "statusLabel",
                Location = new System.Drawing.Point(20, 380),
                Size = new System.Drawing.Size(500, 40),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Arial", 10),
                ForeColor = System.Drawing.Color.Green
            };

            formPanel.Controls.Add(recipientTypeLabel);
            formPanel.Controls.Add(recipientComboBox);
            formPanel.Controls.Add(recipientIDLabel);
            formPanel.Controls.Add(recipientIDTextBox);
            formPanel.Controls.Add(messageLabel);
            formPanel.Controls.Add(messageTextBox);
            formPanel.Controls.Add(sendButton);
            formPanel.Controls.Add(statusLabel);

            this.Controls.Add(formPanel);
            this.ResumeLayout(false);
        }

        private void SendButton_Click(object sender, EventArgs e)
        {
            string recipientType = ((ComboBox)this.Controls["recipientComboBox"]).SelectedItem.ToString();
            string recipientIDStr = ((TextBox)this.Controls["recipientIDTextBox"]).Text;
            string message = ((TextBox)this.Controls["messageTextBox"]).Text;
            Label statusLabel = (Label)this.Controls["statusLabel"];

            if (string.IsNullOrWhiteSpace(recipientIDStr) || string.IsNullOrWhiteSpace(message))
            {
                statusLabel.Text = "Please fill all fields!";
                statusLabel.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int recipientID = int.Parse(recipientIDStr);

            Notification notification = new Notification
            {
                RecipientType = recipientType,
                RecipientID = recipientID,
                Message = message,
                IsRead = false
            };

            if (Repository.SendNotification(notification))
            {
                statusLabel.Text = "Notification sent successfully!";
                statusLabel.ForeColor = System.Drawing.Color.Green;
                ((TextBox)this.Controls["recipientIDTextBox"]).Clear();
                ((TextBox)this.Controls["messageTextBox"]).Clear();
            }
            else
            {
                statusLabel.Text = "Failed to send notification!";
                statusLabel.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
