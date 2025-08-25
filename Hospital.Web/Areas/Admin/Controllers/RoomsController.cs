using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RoomsController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IHospitalInfo _hospitalService;

        public RoomsController(IRoomService roomService, IHospitalInfo hospitalService)
        {
            _roomService = roomService;
            _hospitalService = hospitalService;
        }

        public IActionResult Index(int pageNumber = 1, int pageSize = 10)
        {
            var rooms = _roomService.GetAll(pageNumber, pageSize);
            return View(rooms);
        }

        public IActionResult Create()
        {
            var rooms = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(rooms.Data, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RoomViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _roomService.InsertRoom(vm);
                return RedirectToAction(nameof(Index));
            }

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", vm.HospitalId);
            return View(vm);
        }

        public IActionResult Edit(int id)
        {
            var room = _roomService.GetRoomById(id);
            if (room == null) return NotFound();

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", room.HospitalId);
            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RoomViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _roomService.UpdateRoom(vm);
                return RedirectToAction(nameof(Index));
            }

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", vm.HospitalId);
            return View(vm);
        }

        public IActionResult Delete(int id)
        {
            _roomService.DeleteRoom(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
