
namespace PayrollProcessingSystem.Models
{
    public class SalaryStatement
    {
        public int SalaryId { get; set; }

        public int EmployeeId { get; set; }

        public string EmployeeName { get; set; } = "";

        public string Department { get; set; } = "";

        public string Designation { get; set; } = "";

        public string Month { get; set; } = "";

        public decimal BasicSalary { get; set; }

        public decimal HRA { get; set; }

        public decimal DA { get; set; }

        public decimal Allowance { get; set; }

        public decimal GrossSalary { get; set; }

        public decimal PF { get; set; }

        public decimal Tax { get; set; }

        public decimal TotalDeductions { get; set; }

        public decimal NetSalary { get; set; }
    }
}
