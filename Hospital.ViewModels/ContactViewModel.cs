using Hospital.Models;

namespace Hospital.ViewModels
{
    public class ContactViewModel
    {
        public int Id { get; set; }
        public int HospitalId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public ContactViewModel() { }

        public ContactViewModel(Contact model)
        {
            Id = model.Id;
            HospitalId = model.HospitalId;
            Email = model.Email;
            Phone = model.Phone;
        }
    }
}
