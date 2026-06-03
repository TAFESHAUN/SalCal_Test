using Calculators;

namespace SalCal_Test
{
    [TestClass]
    public sealed class SalaryCalculator_TestClass
    {
        [TestMethod]
        public void AnnualSalary_Test()
        {
            //Arrange - THE DATA & FUNC & OBJ to be tested
            SalaryCalculator salCal = new SalaryCalculator();

            //Act - The thing we are actually testing
            decimal actAnnualSalary = salCal.GetAnnualSalary(50);

            //Assert - Expected (Control) VS the Actual(Live)
            //104000
            Assert.AreEqual(104000,actAnnualSalary);
        }

        [TestMethod]
        public void HourlyWage_Test()
        {
            //Arrange
            SalaryCalculator salCal = new SalaryCalculator();

            //Act
            decimal actHourlyWage = salCal.GetHourlyWage(104000); //104000 output from Test1 > Test2 becomes input
            //Assert
            Assert.AreEqual(50, actHourlyWage);
        }
    }
}
