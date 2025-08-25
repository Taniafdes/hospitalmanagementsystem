using Hospital.Models;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.ViewModels
{
    public class HospitalInfoViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public string Country { get; set; }

        public List<ContactViewModel> Contacts { get; set; } = new List<ContactViewModel>();
        public List<RoomViewModel> Rooms { get; set; } = new List<RoomViewModel>();

        public HospitalInfoViewModel() { }

        public HospitalInfoViewModel(HospitalInfo model)
        {
            Id = model.Id;
            Name = model.Name;
            Type = model.Type;
            City = model.City;
            Pincode = model.Pincode;
            Country = model.Country;

            Contacts = model.Contacts?.Select(c => new ContactViewModel(c)).ToList() ?? new List<ContactViewModel>();
            Rooms = model.Rooms?.Select(r => new RoomViewModel(r)).ToList() ?? new List<RoomViewModel>();
        }

        public HospitalInfo ConvertViewModel()
        {
            var hospital = new HospitalInfo
            {
                Id = this.Id,
                Name = this.Name,
                Type = this.Type,
                City = this.City,
                Pincode = this.Pincode,
                Country = this.Country
            };

            hospital.Contacts = this.Contacts?.Select(c => new Contact
            {
                Id = c.Id,
                Email = c.Email,
                Phone = c.Phone,
                HospitalId = this.Id // fixed
            }).ToList() ?? new List<Contact>();

            hospital.Rooms = this.Rooms?.Select(r => new Room
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Type = r.Type,
                Status = r.Status,
                HospitalId = this.Id // fixed
            }).ToList() ?? new List<Room>();

            return hospital;
        }
    }
}
