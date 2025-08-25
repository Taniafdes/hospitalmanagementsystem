namespace Hospital.Models
{
    public class Payroll
    {
        public int Id { get; set; }

        // FK to AspNetUsers.Id
        public string EmployeeId { get; set; } = string.Empty;
        public ApplicationUser Employee { get; set; } = null!;

        public decimal Salary { get; set; }
        public decimal NetSalary { get; set; }
        public decimal HourlySalary { get; set; }
        public decimal BonusSalary { get; set; }
        public decimal Compensation { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
    }
}
