using Hospital.Models;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using hospitals.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.Services
{
    public class HospitalInfoService : IHospitalInfo
    {
        private readonly IUnitOfWorks _unitOfWork;

        public HospitalInfoService(IUnitOfWorks unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // -------------------------
        // Insert hospital with rooms and contacts
        // -------------------------
        public void InsertHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            if (hospitalInfo == null) return;

            // Convert hospital viewmodel to entity
            var model = hospitalInfo.ConvertViewModel();
            model.Rooms = new List<Room>();
            model.Contacts = new List<Contact>();

            // 1️⃣ Save hospital first to generate Id
            _unitOfWork.GenericRepository<HospitalInfo>().Add(model);
            _unitOfWork.Save();

            // 2️⃣ Insert rooms
            if (hospitalInfo.Rooms != null)
            {
                foreach (var r in hospitalInfo.Rooms)
                {
                    var room = new Room
                    {
                        RoomNumber = r.RoomNumber,
                        Type = r.Type,
                        Status=r.Status,

                        HospitalId = model.Id
                    };
                    _unitOfWork.GenericRepository<Room>().Add(room);
                }
                _unitOfWork.Save();
            }

            // 3️⃣ Insert contacts
            if (hospitalInfo.Contacts != null)
            {
                foreach (var c in hospitalInfo.Contacts)
                {
                    var contact = new Contact
                    {
                        Email = c.Email,
                        Phone = c.Phone,
                        HospitalId = model.Id
                    };
                    _unitOfWork.GenericRepository<Contact>().Add(contact);
                }
                _unitOfWork.Save();
            }
        }

        // -------------------------
        // Update hospital with rooms and contacts
        // -------------------------
        public void UpdateHospitalInfo(HospitalInfoViewModel hospitalInfo)
        {
            if (hospitalInfo == null) return;

            var existingModel = _unitOfWork.GenericRepository<HospitalInfo>().GetById(hospitalInfo.Id);
            if (existingModel == null) return;

            // Update basic fields
            existingModel.Name = hospitalInfo.Name;
            existingModel.Type = hospitalInfo.Type;
            existingModel.City = hospitalInfo.City;
            existingModel.Pincode = hospitalInfo.Pincode;
            existingModel.Country = hospitalInfo.Country;

            _unitOfWork.GenericRepository<HospitalInfo>().Update(existingModel);
            _unitOfWork.Save();

            // -------------------------
            // Update Rooms
            // -------------------------
            var roomRepo = _unitOfWork.GenericRepository<Room>();

            // Remove old rooms
            foreach (var oldRoom in existingModel.Rooms.ToList())
            {
                roomRepo.Delete(oldRoom);
            }
            _unitOfWork.Save();

            // Add new rooms
            if (hospitalInfo.Rooms != null)
            {
                foreach (var r in hospitalInfo.Rooms)
                {
                    var room = new Room
                    {
                        RoomNumber = r.RoomNumber,
                        Type = r.Type,
                        Status = r.Status,
                        HospitalId = existingModel.Id
                    };
                    roomRepo.Add(room);
                }
                _unitOfWork.Save();
            }

            // -------------------------
            // Update Contacts
            // -------------------------
            var contactRepo = _unitOfWork.GenericRepository<Contact>();

            // Remove old contacts
            foreach (var oldContact in existingModel.Contacts.ToList())
            {
                contactRepo.Delete(oldContact);
            }
            _unitOfWork.Save();

            // Add new contacts
            if (hospitalInfo.Contacts != null)
            {
                foreach (var c in hospitalInfo.Contacts)
                {
                    var contact = new Contact
                    {
                        Email = c.Email,
                        Phone = c.Phone,
                        HospitalId = existingModel.Id
                    };
                    contactRepo.Add(contact);
                }
                _unitOfWork.Save();
            }
        }

        // -------------------------
        // Delete hospital (cascade rooms & contacts)
        // -------------------------
        public void DeleteHospitalInfo(int id)
        {
            var model = _unitOfWork.GenericRepository<HospitalInfo>().GetById(id);
            if (model != null)
            {
                _unitOfWork.GenericRepository<HospitalInfo>().Delete(model);
                _unitOfWork.Save();
            }
        }

        // -------------------------
        // Get hospital by Id
        // -------------------------
        public HospitalInfoViewModel GetHospitalById(int hospitalId)
        {
            var model = _unitOfWork.GenericRepository<HospitalInfo>()
                .GetAll()
                .FirstOrDefault(h => h.Id == hospitalId);

            return model != null ? new HospitalInfoViewModel(model) : null;
        }

        // -------------------------
        // Get paginated list
        // -------------------------
        public PagedResult<HospitalInfoViewModel> GetAll(int pageNumber, int pageSize)
        {
            int skip = (pageNumber - 1) * pageSize;
            var repo = _unitOfWork.GenericRepository<HospitalInfo>();

            var modelList = repo.GetAll()
                                .Skip(skip)
                                .Take(pageSize)
                                .ToList();

            var vmList = modelList.Select(m => new HospitalInfoViewModel(m)).ToList();
            int totalCount = repo.GetAll().Count();

            return new PagedResult<HospitalInfoViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // -------------------------
        // Get all hospitals
        // -------------------------
        public IEnumerable<HospitalInfoViewModel> GetAllHospitals()
        {
            return _unitOfWork.GenericRepository<HospitalInfo>()
                .GetAll()
                .Select(h => new HospitalInfoViewModel(h))
                .ToList();
        }
    }
}
