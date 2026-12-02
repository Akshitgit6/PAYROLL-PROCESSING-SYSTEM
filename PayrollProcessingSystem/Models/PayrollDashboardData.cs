
using System.Collections.Generic;

namespace PayrollProcessingSystem.Models
{
    public class PayrollDashboardData
    {
        public int TotalEmployees { get; set; }

        public int TotalPayrollProcessed { get; set; }

        public decimal MonthlyPayrollTotal { get; set; }

        public List<PayrollDashboardRecord> RecentRecords { get; set; }
            = new List<PayrollDashboardRecord>();
    }

    public class PayrollDashboardRecord
    {
        public int SalaryId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = "";

        public string Department { get; set; } = "";

        public string Month { get; set; } = "";

        public decimal GrossSalary { get; set; }

        public decimal NetSalary { get; set; }
    }
}
