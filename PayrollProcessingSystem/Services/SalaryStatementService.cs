
using Microsoft.Data.Sqlite;
using PayrollProcessingSystem.Data;
using PayrollProcessingSystem.Models;

namespace PayrollProcessingSystem.Services
{
    public class SalaryStatementService
    {
        public SalaryStatement? GetSalaryStatement(
            int employeeId,
            string month)
        {
            using var connection = DatabaseHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    S.SalaryId,
                    E.EmployeeId,
                    E.Name,
                    E.Department,
                    E.Designation,
                    S.Month,
                    S.BasicSalary,
                    S.HRA,
                    S.DA,
                    S.Allowance,
                    S.GrossSalary,
                    S.PF,
                    S.Tax,
                    S.TotalDeductions,
                    S.NetSalary

                FROM SalaryRecords S

                INNER JOIN Employees E
                ON S.EmployeeId = E.EmployeeId

                WHERE S.EmployeeId = @EmployeeId
                AND S.Month = @Month;
            ";

            using var command =
                new SqliteCommand(query, connection);

            command.Parameters.AddWithValue(
                "@EmployeeId", employeeId);

            command.Parameters.AddWithValue(
                "@Month", month);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return new SalaryStatement
            {
                SalaryId = reader.GetInt32(0),
                EmployeeId = reader.GetInt32(1),
                EmployeeName = reader.GetString(2),
                Department = reader.GetString(3),
                Designation = reader.GetString(4),
                Month = reader.GetString(5),

                BasicSalary = Convert.ToDecimal(reader.GetDouble(6)),
                HRA = Convert.ToDecimal(reader.GetDouble(7)),
                DA = Convert.ToDecimal(reader.GetDouble(8)),
                Allowance = Convert.ToDecimal(reader.GetDouble(9)),
                GrossSalary = Convert.ToDecimal(reader.GetDouble(10)),
                PF = Convert.ToDecimal(reader.GetDouble(11)),
                Tax = Convert.ToDecimal(reader.GetDouble(12)),
                TotalDeductions = Convert.ToDecimal(reader.GetDouble(13)),
                NetSalary = Convert.ToDecimal(reader.GetDouble(14))
            };
        }
    }
}
