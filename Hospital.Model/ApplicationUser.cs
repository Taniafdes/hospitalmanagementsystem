using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Hospital.Models
{
    public class ApplicationUser : IdentityUser
    {
        // existing properties
        public string Name { get; set; } = string.Empty;
        public int Gender { get; set; }
        public string Nationality { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string Specialist { get; set; } = string.Empty;

        // ✅ Department is now optional
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        // navigation properties
        public ICollection<Appointment> DoctorAppointments { get; set; } = new List<Appointment>();
        public ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
        public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();
    }
}
