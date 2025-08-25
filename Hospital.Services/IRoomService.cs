using Hospital.ViewModels;
using hospitals.Utilities;

namespace Hospital.Services
{
    public interface IRoomService
    {
        PagedResult<RoomViewModel> GetAll(int pageNumber, int pageSize);
        RoomViewModel GetRoomById(int RoomId);
        void InsertRoom(RoomViewModel room);
        void UpdateRoom(RoomViewModel room);
        void DeleteRoom(int id);
    }
}
