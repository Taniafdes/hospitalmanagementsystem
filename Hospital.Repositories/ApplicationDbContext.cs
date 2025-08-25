using Hospital.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Repositories
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<HospitalInfo> HospitalInfos { get; set; }
        public DbSet<Insurance> Insurances { get; set; }
        public DbSet<Lab> Labs { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<MedicineReport> MedicineReports { get; set; }
        public DbSet<PatientReport> PatientReports { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<PrescribedMedicine> PrescribedMedicines { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<TestPrice> TestPrices { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // -------------------------
            // ApplicationUser ↔ Department
            // -------------------------
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // -------------------------
            // PatientReport Relations
            // -------------------------
            builder.Entity<PatientReport>()
                .HasOne(r => r.Doctor)
                .WithMany()
                .HasForeignKey(r => r.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PatientReport>()
                .HasOne(r => r.Patient)
                .WithMany()
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------
            // Appointment Relations
            // -------------------------
            builder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(u => u.DoctorAppointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(u => u.PatientAppointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------
            // Bill Relations
            // -------------------------
            builder.Entity<Bill>()
                .HasMany(b => b.TestPrices)
                .WithOne(tp => tp.Bill)
                .HasForeignKey(tp => tp.BillId)
                .OnDelete(DeleteBehavior.Restrict);

            // -------------------------
            // Lab Relations
            // -------------------------
            builder.Entity<Lab>()
                .HasMany(l => l.TestPrices)
                .WithOne(tp => tp.Lab)
                .HasForeignKey(tp => tp.LabId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Contact>()
                .HasOne(c => c.HospitalInfo)
                .WithMany(h => h.Contacts)
                .HasForeignKey(c => c.HospitalId)
                .OnDelete(DeleteBehavior.Cascade); 

            builder.Entity<Room>()
                .HasOne(r => r.HospitalInfo)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HospitalId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Bill>()
                .Property(b => b.MedicineCharge)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Bill>()
                .Property(b => b.RoomCharge)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Bill>()
                .Property(b => b.OperationCharge)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Bill>()
                .Property(b => b.Advance)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Bill>()
                .Property(b => b.TotalBill)
                .HasColumnType("decimal(18,2)");
        }
    }
}
