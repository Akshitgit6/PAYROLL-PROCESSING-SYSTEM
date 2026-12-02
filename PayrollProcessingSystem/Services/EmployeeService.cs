
using Microsoft.Data.Sqlite;
using PayrollProcessingSystem.Data;
using PayrollProcessingSystem.Models;
using System;
using System.Collections.Generic;

namespace PayrollProcessingSystem.Services
{
    public class EmployeeService
    {
        // CREATE: Add Employee
        public void AddEmployee(Employee employee)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Employees
                (Name, Department, Designation, BasicSalary)
                VALUES
                (@Name, @Department, @Designation, @BasicSalary);
            ";

            using var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue(
                "@BasicSalary", (double)employee.BasicSalary);

            command.ExecuteNonQuery();
        }

        // READ: Get All Employees
        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = "SELECT * FROM Employees";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Employee employee = new Employee
                {
                    EmployeeId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Department = reader.GetString(2),
                    Designation = reader.GetString(3),
                    BasicSalary = Convert.ToDecimal(reader.GetDouble(4))
                };

                employees.Add(employee);
            }

            return employees;
        }

        // UPDATE: Modify Employee
        public void UpdateEmployee(Employee employee)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Employees
                SET Name = @Name,
                    Department = @Department,
                    Designation = @Designation,
                    BasicSalary = @BasicSalary
                WHERE EmployeeId = @EmployeeId;
            ";

            using var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            command.Parameters.AddWithValue("@Name", employee.Name);
            command.Parameters.AddWithValue("@Department", employee.Department);
            command.Parameters.AddWithValue("@Designation", employee.Designation);
            command.Parameters.AddWithValue(
                "@BasicSalary", (double)employee.BasicSalary);

            int rows = command.ExecuteNonQuery();

            if (rows == 0)
                throw new InvalidOperationException("Employee not found.");
        }

        // DELETE: Remove Employee Safely
        public void DeleteEmployee(int employeeId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // Check whether payroll records exist
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM SalaryRecords
                    WHERE EmployeeId = @EmployeeId;
                ";

                using var checkCommand =
                    new SqliteCommand(checkQuery, connection, transaction);

                checkCommand.Parameters.AddWithValue(
                    "@EmployeeId", employeeId);

                long payrollCount =
                    (long)checkCommand.ExecuteScalar()!;

                // Preserve employee if payroll history exists
                if (payrollCount > 0)
                {
                    throw new InvalidOperationException(
                        "This employee cannot be deleted because payroll " +
                        "records exist. Employee salary history must be preserved.");
                }

                // Delete employee if no payroll records exist
                string deleteQuery = @"
                    DELETE FROM Employees
                    WHERE EmployeeId = @EmployeeId;
                ";

                using var deleteCommand =
                    new SqliteCommand(deleteQuery, connection, transaction);

                deleteCommand.Parameters.AddWithValue(
                    "@EmployeeId", employeeId);

                int rows = deleteCommand.ExecuteNonQuery();

                if (rows == 0)
                    throw new InvalidOperationException("Employee not found.");

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
