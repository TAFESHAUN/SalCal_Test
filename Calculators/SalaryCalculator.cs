namespace Calculators
{
    public class SalaryCalculator
    {
        const int HoursInAYear = 2080;

        public decimal GetAnnualSalary(decimal hourlyWage) => hourlyWage * HoursInAYear;

        public decimal GetHourlyWage(decimal annualSalary) => annualSalary / HoursInAYear;

        //public decimal GetAnnualSalary(decimal hourlyWage)
        //{
        //    decimal annualSalary = hourlyWage * HoursInAYear;

        //    return annualSalary;
        //}

        //public decimal GetHourlyWage(decimal annualSalary)
        //{
        //    decimal hourlyWage = annualSalary / HoursInAYear;

        //    return hourlyWage;
        //}
    }
}
