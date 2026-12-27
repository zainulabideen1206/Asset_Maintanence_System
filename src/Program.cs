using PlazaManagementSystem.Data;
using PlazaManagementSystem.Forms;

namespace PlazaManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Global friendly exception handling (NFR-02)
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"An unexpected error occurred:\n{e.Exception.Message}",
                    "Plaza Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // Quick database connectivity check on startup
            if (!DbConnection.TestConnection(out string error))
            {
                MessageBox.Show(
                    "Could not connect to SQL Server database 'PlazaDB'.\n\n" +
                    "Please make sure:\n" +
                    "1. SQL Server is running.\n" +
                    "2. You ran Database/01_CreateDatabase.sql, 02_CreateTables.sql, and 03_InsertSampleData.sql in SSMS.\n" +
                    "3. appsettings.json has the correct server name.\n\n" +
                    "Details: " + error,
                    "Database Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
