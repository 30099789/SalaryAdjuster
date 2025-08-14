using SalaryAdjuster;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("Salary Adjuster Application");
        Console.WriteLine("=================================");
        Console.WriteLine("1. Adjust Salary for Permanent Employee");
        Console.WriteLine("2. Adjust Hourly Rate for Contract Employee");
        Console.WriteLine("3. Adjust Stipend for Intern");
        Console.WriteLine("4. Exit");
        Console.WriteLine("=================================");
        // Main menu for the salary adjustment application
        while (true)
        {
            Console.WriteLine();
            Console.Write("Select an option (1-4): ");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:// Adjust salary for permanent employee
                    AdjustPermEmployeeSalary();
                    break;
                case 2:// Adjust hourly rate for contract employee
                    AdjustContractEmployeeHourlyRate();
                    break;
                case 3:// Adjust stipend for intern
                    AdjustInternStipend();
                    break;
                case 4:// Exit the application
                    Console.WriteLine("Exiting the application.");
                    return;
                default:// Handle invalid input
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
            Console.WriteLine("Operation completed successfully.");

        }
        Console.WriteLine("Thank you for using the Salary Adjuster Application!");
    }
    // Methods for adjusting salaries, hourly rates, and stipends for different employee types
    public static void AdjustPermEmployeeSalary()
    {
        // Adjust salary for permanent employee
        Console.Write("Enter Permanent Employee Salary: ");
        decimal salary = decimal.Parse(Console.ReadLine());
        PermanentEmployee permanentEmployee = new PermanentEmployee(salary);
        permanentEmployee.AdjustPermanentEmployeeSalary();
        Console.Write("Is the employee loyal?");
        string loyaltyResponse = Console.ReadLine().ToLower();
        if (loyaltyResponse == "yes")
        {
            permanentEmployee.LoyatyBonus(1000);
            Console.WriteLine("Loyalty bonus applied.");
        }
        else
        {
            Console.WriteLine("No loyalty bonus applied.");
        }
        Console.WriteLine($"Permanent Employee new salary after adjustment: {permanentEmployee.Salary:C}");
    }
    public static void AdjustContractEmployeeHourlyRate()
    {
        // Adjust hourly rate for contract employee
        Console.Write("Enter Contract Employee Hourly Rate: ");
        decimal contractRate = decimal.Parse(Console.ReadLine());
        // Create a ContractEmployee object and adjust the hourly rate
        ContractEmployee contractEmployee = new ContractEmployee(contractRate);
        contractEmployee.AdjustHourlyRate();
        Console.WriteLine($"Contract Employee new hourly rate after adjustment: {contractEmployee.ContractRate:C}");
    }
    public static void AdjustInternStipend()
    {
        Console.Write("Enter Intern Stipend: ");
        decimal stipend = decimal.Parse(Console.ReadLine());
        Intern intern = new Intern(stipend);
        intern.AdjustStipend();
        Console.WriteLine($"Intern new stipend after adjustment: {intern.Stipend:C}");
    }
}