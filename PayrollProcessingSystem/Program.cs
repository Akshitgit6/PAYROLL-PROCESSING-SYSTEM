
using PayrollProcessingSystem.Data;

namespace PayrollProcessingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Initialize SQLite Database
            DatabaseHelper.InitializeDatabase();

            // Start Windows Forms Application
            Application.Run(new Form1());
        }
    }
}
