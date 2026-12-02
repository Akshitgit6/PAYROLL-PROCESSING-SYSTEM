
using Microsoft.Data.Sqlite;
using PayrollProcessingSystem.Data;
using PayrollProcessingSystem.Models;
using PayrollCalculator;
using System;
using System.Collections.Generic;

namespace PayrollProcessingSystem.Services
{
    public class PayrollService
    {
        private readonly SalaryCalculator calculator =
            new SalaryCalculator();

        // CALCULATE PAYROLL
        public SalaryBreakdown CalculatePayroll(decimal basicSalary)
        {
            return calculator.CalculateSalary(basicSalary);
        }

        // SAVE PAYROLL
        public void SavePayroll(
            int employeeId,
            string month,
            SalaryBreakdown salary)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string checkQuery = @"
                SELECT COUNT(*)
                FROM SalaryRecords
                WHERE EmployeeId = @EmployeeId
                AND Month = @Month;
            ";

            using var checkCommand =
                new SqliteCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue(
                "@EmployeeId", employeeId);

            checkCommand.Parameters.AddWithValue(
                "@Month", month);

            long count = (long)checkCommand.ExecuteScalar()!;

            if (count > 0)
            {
                throw new InvalidOperationException(
                    "Payroll for this employee and month already exists.");
            }

            string insertQuery = @"
                INSERT INTO SalaryRecords
                (
                    EmployeeId,
                    Month,
                    BasicSalary,
                    HRA,
                    DA,
                    Allowance,
                    GrossSalary,
                    PF,
                    Tax,
                    TotalDeductions,
                    NetSalary
                )
                VALUES
                (
                    @EmployeeId,
                    @Month,
                    @BasicSalary,
                    @HRA,
                    @DA,
                    @Allowance,
                    @GrossSalary,
                    @PF,
                    @Tax,
                    @TotalDeductions,
                    @NetSalary
                );
            ";

            using var command =
                new SqliteCommand(insertQuery, connection);

            command.Parameters.AddWithValue("@EmployeeId", employeeId);
            command.Parameters.AddWithValue("@Month", month);

            command.Parameters.AddWithValue(
                "@BasicSalary", (double)salary.BasicSalary);

            command.Parameters.AddWithValue(
                "@HRA", (double)salary.HRA);

            command.Parameters.AddWithValue(
                "@DA", (double)salary.DA);

            command.Parameters.AddWithValue(
                "@Allowance", (double)salary.Allowance);

            command.Parameters.AddWithValue(
                "@GrossSalary", (double)salary.GrossSalary);

            command.Parameters.AddWithValue(
                "@PF", (double)salary.PF);

            command.Parameters.AddWithValue(
                "@Tax", (double)salary.Tax);

            command.Parameters.AddWithValue(
                "@TotalDeductions", (double)salary.TotalDeductions);

            command.Parameters.AddWithValue(
                "@NetSalary", (double)salary.NetSalary);

            command.ExecuteNonQuery();
        }

        // GET DASHBOARD DATA
        public PayrollDashboardData GetDashboardData()
        {
            PayrollDashboardData dashboard =
                new PayrollDashboardData();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            // TOTAL EMPLOYEES
            string employeeQuery = @"
                SELECT COUNT(*)
                FROM Employees;
            ";

            using (var command =
                new SqliteCommand(employeeQuery, connection))
            {
                dashboard.TotalEmployees =
                    Convert.ToInt32(command.ExecuteScalar());
            }

            // TOTAL PAYROLL RECORDS
            string payrollCountQuery = @"
                SELECT COUNT(*)
                FROM SalaryRecords;
            ";

            using (var command =
                new SqliteCommand(payrollCountQuery, connection))
            {
                dashboard.TotalPayrollProcessed =
                    Convert.ToInt32(command.ExecuteScalar());
            }

            // CURRENT MONTH PAYROLL TOTAL
            string currentMonth =
                DateTime.Now.ToString("yyyy-MM");

            string monthlyQuery = @"
                SELECT COALESCE(SUM(NetSalary), 0)
                FROM SalaryRecords
                WHERE Month = @Month;
            ";

            using (var command =
                new SqliteCommand(monthlyQuery, connection))
            {
                command.Parameters.AddWithValue(
                    "@Month", currentMonth);

                dashboard.MonthlyPayrollTotal =
                    Convert.ToDecimal(command.ExecuteScalar());
            }

            // RECENT PAYROLL RECORDS
            string recentQuery = @"
                SELECT
                    S.SalaryId,
                    S.EmployeeId,
                    E.Name,
                    E.Department,
                    S.Month,
                    S.GrossSalary,
                    S.NetSalary
                FROM SalaryRecords S
                INNER JOIN Employees E
                    ON S.EmployeeId = E.EmployeeId
                ORDER BY S.SalaryId DESC
                LIMIT 5;
            ";

            using (var command =
                new SqliteCommand(recentQuery, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    PayrollDashboardRecord record =
                        new PayrollDashboardRecord
                        {
                            SalaryId = reader.GetInt32(0),
                            EmployeeId = reader.GetInt32(1),
                            EmployeeName = reader.GetString(2),
                            Department = reader.GetString(3),
                            Month = reader.GetString(4),
                            GrossSalary =
                                Convert.ToDecimal(reader.GetDouble(5)),
                            NetSalary =
                                Convert.ToDecimal(reader.GetDouble(6))
                        };

                    dashboard.RecentRecords.Add(record);
                }
            }

            return dashboard;
        }
    }
}
