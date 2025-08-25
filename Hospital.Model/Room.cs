using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hospital.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public string Status { get; set; }

        [ForeignKey("HospitalInfo")]
        public int HospitalId { get; set; }

        public virtual HospitalInfo HospitalInfo { get; set; }
    }
}
