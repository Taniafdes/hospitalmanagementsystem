using Hospital.Services;
using Hospital.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Hospital.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactsController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IHospitalInfo _hospitalService;

        public ContactsController(IContactService contactService, IHospitalInfo hospitalService)
        {
            _contactService = contactService;
            _hospitalService = hospitalService;
        }

        public IActionResult Index(int pageNumber = 1, int pageSize = 10)
        {
            var contacts = _contactService.GetAll(pageNumber, pageSize);
            return View(contacts);
        }

        public IActionResult Create()
        {
            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ContactViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _contactService.InsertContact(vm);
                return RedirectToAction(nameof(Index));
            }

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", vm.HospitalId);
            return View(vm);
        }

        public IActionResult Edit(int id)
        {
            var contact = _contactService.GetContactById(id);
            if (contact == null) return NotFound();

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", contact.HospitalId);
            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ContactViewModel vm)
        {
            if (ModelState.IsValid)
            {
                _contactService.UpdateContact(vm);
                return RedirectToAction(nameof(Index));
            }

            var hospitals = _hospitalService.GetAll(1, 1000);
            ViewBag.Hospitals = new SelectList(hospitals.Data, "Id", "Name", vm.HospitalId);
            return View(vm);
        }

        public IActionResult Delete(int id)
        {
            _contactService.DeleteContact(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
