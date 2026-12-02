
namespace PayrollCalculator
{
    public class SalaryCalculator
    {
        public SalaryBreakdown CalculateSalary(decimal basicSalary)
        {
            if (basicSalary <= 0)
            {
                throw new ArgumentException(
                    "Basic salary must be greater than zero.");
            }

            decimal hra = basicSalary * 0.40m;
            decimal da = basicSalary * 0.10m;
            decimal allowance = basicSalary * 0.05m;

            decimal grossSalary =
                basicSalary + hra + da + allowance;

            decimal pf = basicSalary * 0.12m;
            decimal tax = grossSalary * 0.05m;

            decimal totalDeductions = pf + tax;

            decimal netSalary = grossSalary - totalDeductions;

            return new SalaryBreakdown
            {
                BasicSalary = Round(basicSalary),
                HRA = Round(hra),
                DA = Round(da),
                Allowance = Round(allowance),
                GrossSalary = Round(grossSalary),
                PF = Round(pf),
                Tax = Round(tax),
                TotalDeductions = Round(totalDeductions),
                NetSalary = Round(netSalary)
            };
        }

        private decimal Round(decimal amount)
        {
            return Math.Round(
                amount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
