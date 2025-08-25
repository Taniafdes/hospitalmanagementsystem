using Hospital.Models;
using Hospital.Repositories.Interfaces;
using Hospital.ViewModels;
using hospitals.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Hospital.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWorks _unitOfWork;

        public RoomService(IUnitOfWorks unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void DeleteRoom(int id)
        {
            var model = _unitOfWork.GenericRepository<Room>().GetById(id);
            if (model != null)
            {
                _unitOfWork.GenericRepository<Room>().Delete(model);
                _unitOfWork.Save();
            }
        }

        public PagedResult<RoomViewModel> GetAll(int pageNumber, int pageSize)
        {
            int skip = (pageNumber - 1) * pageSize;

            var repo = _unitOfWork.GenericRepository<Room>();
            var query = repo.GetAll().Include(c => c.HospitalInfo);

            int totalCount = query.Count();

            var modelList = query
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            var vmList = modelList.Select(m => new RoomViewModel(m)).ToList();

            return new PagedResult<RoomViewModel>
            {
                Data = vmList,
                TotalItems = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public RoomViewModel GetRoomById(int roomId)
        {
            var model = _unitOfWork.GenericRepository<Room>()
                .GetAll()
                .Include(c => c.HospitalInfo)
                .FirstOrDefault(c => c.Id == roomId);

            return model != null ? new RoomViewModel(model) : null;
        }

        public void InsertRoom(RoomViewModel room)
        {
            if (room == null) return;

            var model = new Room
            {
                RoomNumber = room.RoomNumber,
                Type = room.Type,
                Status=room.Status,
                HospitalId = room.HospitalId
            };

            _unitOfWork.GenericRepository<Room>().Add(model);
            _unitOfWork.Save();
        }

        public void UpdateRoom(RoomViewModel room)
        {
            if (room == null) return;

            var existingModel = _unitOfWork.GenericRepository<Room>().GetById(room.Id);
            if (existingModel != null)
            {
                existingModel.RoomNumber = room.RoomNumber;
                existingModel.Type = room.Type;
                existingModel.Status = room.Status;
                existingModel.HospitalId = room.HospitalId;

                _unitOfWork.GenericRepository<Room>().Update(existingModel);
                _unitOfWork.Save();
            }
        }
    }
}
