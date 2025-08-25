namespace Hospital.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Description { get; set; } = string.Empty;

        // Doctor (AspNetUsers)
        public string DoctorId { get; set; } = string.Empty;
        public ApplicationUser Doctor { get; set; } = null!;

        // Patient (AspNetUsers)
        public string PatientId { get; set; } = string.Empty;
        public ApplicationUser Patient { get; set; } = null!;
    }
}
