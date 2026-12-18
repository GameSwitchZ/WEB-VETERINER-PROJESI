


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class ClinicController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClinicController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var clinics = await _context.Clinics
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(clinics);
        }
        [AllowAnonymous]
        public async Task<IActionResult> PublicIndex()
        {
            var clinics = await _context.Clinics
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(clinics);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["FormTitle"] = "Yeni Kayıt";
            ViewData["FormAction"] = "Create";
            return View("Form", new ClinicFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClinicFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", model);
            }

            var clinic = new Clinic
            {
                Name = model.Name,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
                OpeningHours = model.OpeningHours
            };

            _context.Clinics.Add(clinic);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Klinik başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);

            if (clinic == null)
            {
                return NotFound();
            }

            var model = new ClinicFormViewModel
            {
                Name = clinic.Name,
                Address = clinic.Address,
                PhoneNumber = clinic.PhoneNumber,
                Email = clinic.Email,
                OpeningHours = clinic.OpeningHours
            };

            ViewData["FormTitle"] = "Klinik Düzenle";
            ViewData["FormAction"] = "Edit";

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ClinicFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["FormTitle"] = "Klinik Düzenle";
                return View("Form", model);
            }

            var clinic = await _context.Clinics.FindAsync(id);

            if (clinic == null)
            {
                return NotFound();
            }

            clinic.Name = model.Name;
            clinic.Address = model.Address;
            clinic.PhoneNumber = model.PhoneNumber;
            clinic.Email = model.Email;
            clinic.OpeningHours = model.OpeningHours;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Klinik bilgileri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var clinic = await _context.Clinics.FindAsync(id);

            if (clinic == null)
            {
                return NotFound();
            }

            bool hasVeterinarians = await _context.Veterinarians
                .AnyAsync(v => v.ClinicId == id);

            bool hasServices = await _context.ClinicServices
                .AnyAsync(s => s.ClinicId == id);

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.ClinicId == id);

            if (hasVeterinarians || hasServices || hasAppointments)
            {
                TempData["ErrorMessage"] =
                    "Bu kliniğe bağlı veteriner, hizmet veya randevu bulunduğu için silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.Clinics.Remove(clinic);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Klinik silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
