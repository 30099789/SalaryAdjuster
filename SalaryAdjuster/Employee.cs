using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalaryAdjuster
{
    public class Employee
    {
        // Base class for employees, can be extended for specific employee types
    }
    public class PermanentEmployee : Employee
    {
        public decimal Salary { get; set; }

        public PermanentEmployee(decimal salary)
        {
            Salary = salary;

        }
        public void AdjustPermanentEmployeeSalary()
        {
            Salary += Salary * 10/100;

        }
        public void LoyatyBonus(decimal bonusAmount)
        {
            bonusAmount = 1000; // Assuming a fixed bonus amount for simplicity
            Salary += bonusAmount;
        }
    }
    public class ContractEmployee : Employee
    {
        public decimal ContractRate { get; set; }
        public int HoursWorked { get; set; }
        public ContractEmployee(decimal contractRate)
        {
            ContractRate = contractRate;
        }
        public void AdjustHourlyRate()
        {
            ContractRate += ContractRate * 5 / 100;
        }
    }
    public class Intern : Employee
    {
        public decimal Stipend { get; set; }
        public Intern(decimal stipend)
        {
            Stipend = stipend;
        }
        public void AdjustStipend()
        {
            Stipend += Stipend + 200;
        }
    }

}