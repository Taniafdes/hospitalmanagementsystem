using Hospital.Models;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using hospitals.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.Services
{
    public class ContactService : IContactService
    {
        private readonly IUnitOfWorks _unitOfWork;

        public ContactService(IUnitOfWorks unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void DeleteContact(int id)
        {
            var model = _unitOfWork.GenericRepository<Contact>().GetById(id);
            if (model != null)
            {
                _unitOfWork.GenericRepository<Contact>().Delete(model);
                _unitOfWork.Save();
            }
        }

        public PagedResult<ContactViewModel> GetAll(int pageNumber, int pageSize)
        {
            int skip = (pageNumber - 1) * pageSize;

            var repo = _unitOfWork.GenericRepository<Contact>();
            var query = repo.GetAll().Include(c => c.HospitalInfo);

            int totalCount = query.Count();

            var modelList = query
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            var vmList = modelList.Select(m => new ContactViewModel(m)).ToList();

            return new PagedResult<ContactViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public ContactViewModel GetContactById(int contactId)
        {
            var model = _unitOfWork.GenericRepository<Contact>()
                .GetAll()
                .Include(c => c.HospitalInfo)
                .FirstOrDefault(c => c.Id == contactId);

            return model != null ? new ContactViewModel(model) : null;
        }

        public void InsertContact(ContactViewModel contact)
        {
            if (contact == null) return;

            var model = new Contact
            {
                Email = contact.Email,
                Phone = contact.Phone,
                HospitalId = contact.HospitalId
            };

            _unitOfWork.GenericRepository<Contact>().Add(model);
            _unitOfWork.Save();
        }

        public void UpdateContact(ContactViewModel contact)
        {
            if (contact == null) return;

            var existingModel = _unitOfWork.GenericRepository<Contact>().GetById(contact.Id);
            if (existingModel != null)
            {
                existingModel.Phone = contact.Phone;
                existingModel.Email = contact.Email;
                existingModel.HospitalId = contact.HospitalId;

                _unitOfWork.GenericRepository<Contact>().Update(existingModel);
                _unitOfWork.Save();
            }
        }
    }
}
