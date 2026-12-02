
namespace PayrollCalculator
{
    public class SalaryBreakdown
    {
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
