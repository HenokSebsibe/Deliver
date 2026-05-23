using System;
using System.Windows.Forms;
using FoodyExpress.Data;
using FoodyExpress.Forms;

namespace FoodyExpress
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Test database connection
            if (!DatabaseConnection.TestConnection())
            {
                MessageBox.Show(
                    "Failed to connect to database!\n\n" +
                    "Please ensure SQL Server is running and the connection string is correct.\n\n" +
                    "Connection String:\n" +
                    "Server=localhost;Database=FoodyExpressDB;Integrated Security=true;",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // Start application with login form
            Application.Run(new LoginForm());
        }
    }
}
