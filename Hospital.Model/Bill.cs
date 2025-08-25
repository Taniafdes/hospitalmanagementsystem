using System.Collections.Generic;

namespace Hospital.Models
{
    public class Bill
    {
        public int Id { get; set; }
        public int BillNumber { get; set; }

        public int? InsuranceId { get; set; }
        public Insurance Insurance { get; set; }

        public string PatientId { get; set; }
        public ApplicationUser Patient { get; set; }

        public int DoctorCharge { get; set; }
        public decimal MedicineCharge { get; set; }
        public decimal RoomCharge { get; set; }
        public decimal OperationCharge { get; set; }
        public int NoOfDays { get; set; }
        public int NursingCharge { get; set; }
        public int LabCharge { get; set; }
        public decimal Advance { get; set; }

        public decimal TotalBill { get; set; }

        // Navigation property for related TestPrices
        public ICollection<TestPrice> TestPrices { get; set; } = new List<TestPrice>();
    }
}
