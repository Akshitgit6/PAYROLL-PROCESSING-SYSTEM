
using Microsoft.Data.Sqlite;
using System.IO;

namespace PayrollProcessingSystem.Data
{
    public static class DatabaseHelper
    {
        private static readonly string FolderPath =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private static readonly string DatabasePath =
            Path.Combine(FolderPath, "PayrollDB.db");

        private static readonly string ConnectionString =
            $"Data Source={DatabasePath}";

        // Create database connection
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        // Initialize database and create tables
        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(FolderPath);

            using var connection = GetConnection();

            connection.Open();

            // Enable foreign key constraints
            using (var pragma = new SqliteCommand(
                "PRAGMA foreign_keys = ON;", connection))
            {
                pragma.ExecuteNonQuery();
            }

            string query = @"
                CREATE TABLE IF NOT EXISTS Employees
                (
                    EmployeeId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Department TEXT NOT NULL,
                    Designation TEXT NOT NULL,
                    BasicSalary REAL NOT NULL
                );

                
                CREATE TABLE IF NOT EXISTS SalaryRecords
                (
                    SalaryId INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Month TEXT NOT NULL,
                    BasicSalary REAL NOT NULL DEFAULT 0,
                    HRA REAL NOT NULL DEFAULT 0,
                    DA REAL NOT NULL DEFAULT 0,
                    Allowance REAL NOT NULL DEFAULT 0,
                    GrossSalary REAL NOT NULL,
                    PF REAL NOT NULL DEFAULT 0,
                    Tax REAL NOT NULL DEFAULT 0,
                    TotalDeductions REAL NOT NULL,
                    NetSalary REAL NOT NULL,

                    FOREIGN KEY(EmployeeId)
                    REFERENCES Employees(EmployeeId),

                    UNIQUE(EmployeeId, Month)
                );

            ";

            using var command =
                new SqliteCommand(query, connection);

            command.ExecuteNonQuery();

            AddColumnIfMissing(connection, "BasicSalary", "REAL NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, "HRA", "REAL NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, "DA", "REAL NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, "Allowance", "REAL NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, "PF", "REAL NOT NULL DEFAULT 0");
            AddColumnIfMissing(connection, "Tax", "REAL NOT NULL DEFAULT 0");

        }


        private static void AddColumnIfMissing(
            SqliteConnection connection,
            string columnName,
            string columnDefinition)
        {
            using var checkCommand = new SqliteCommand(
                "PRAGMA table_info(SalaryRecords);",
                connection);

            using var reader = checkCommand.ExecuteReader();

            bool exists = false;

            while (reader.Read())
            {
                if (reader.GetString(1) == columnName)
                {
                    exists = true;
                    break;
                }
            }

            reader.Close();

            if (!exists)
            {
                using var alterCommand = new SqliteCommand(
                    $"ALTER TABLE SalaryRecords ADD COLUMN {columnName} {columnDefinition};",
                    connection);

                alterCommand.ExecuteNonQuery();
            }
        }

    }
}
