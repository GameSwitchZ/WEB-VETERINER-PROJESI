
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize(Roles = ApplicationRoles.Admin)]
    public class VeterinarianController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeterinarianController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task LoadClinicsAsync()
        {
            var clinics = await _context.Clinics
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Clinics = new SelectList(
                clinics,
                "Id",
                "Name"
            );
        }
        [AllowAnonymous]
        public async Task<IActionResult> PublicIndex()
        {
            var veterinarians = await _context.Veterinarians
                .Include(v => v.Clinic)
                .AsNoTracking()
                .OrderBy(v => v.FirstName)
                .ToListAsync();

            return View(veterinarians);
        }
        public async Task<IActionResult> Index()
        {
            var veterinarians = await _context.Veterinarians
                .Include(v => v.Clinic)
                .AsNoTracking()
                .OrderBy(v => v.LastName)
                .ToListAsync();

            return View(veterinarians);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadClinicsAsync();

            if (!(ViewBag.Clinics as SelectList)!.Any())
            {
                TempData["ErrorMessage"] =
                    "Önce bir klinik oluşturmalısınız.";

                return RedirectToAction("Create", "Clinic");
            }
            ViewData["FormTitle"] = "Yeni Kayıt";
            ViewData["FormAction"] = "Create";

            return View("Form", new VeterinarianFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VeterinarianFormViewModel model)
        {
            bool clinicExists = await _context.Clinics
                .AnyAsync(c => c.Id == model.ClinicId);

            if (!clinicExists)
            {
                ModelState.AddModelError(
                    nameof(model.ClinicId),
                    "Seçilen klinik bulunamadı."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadClinicsAsync();
                return View("Form", model);
            }

            var veterinarian = new Veterinarian
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Specialization = model.Specialization,
                WorkingDays = model.WorkingDays,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                ClinicId = model.ClinicId
            };

            _context.Veterinarians.Add(veterinarian);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Veteriner başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veterinarian = await _context.Veterinarians
                .FindAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            await LoadClinicsAsync();

            var model = new VeterinarianFormViewModel
            {
                FirstName = veterinarian.FirstName,
                LastName = veterinarian.LastName,
                Email = veterinarian.Email,
                PhoneNumber = veterinarian.PhoneNumber,
                Specialization = veterinarian.Specialization,
                WorkingDays = veterinarian.WorkingDays,
                StartTime = veterinarian.StartTime,
                EndTime = veterinarian.EndTime,
                ClinicId = veterinarian.ClinicId
            };

            ViewData["FormTitle"] = "Veteriner Düzenle";
            ViewData["FormAction"] = "Edit";
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            VeterinarianFormViewModel model)
        {
            var veterinarian = await _context.Veterinarians
                .FindAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            bool clinicExists = await _context.Clinics
                .AnyAsync(c => c.Id == model.ClinicId);

            if (!clinicExists)
            {
                ModelState.AddModelError(
                    nameof(model.ClinicId),
                    "Seçilen klinik bulunamadı."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadClinicsAsync();
                ViewData["FormTitle"] = "Veteriner Düzenle";
                return View("Form", model);
            }

            veterinarian.FirstName = model.FirstName;
            veterinarian.LastName = model.LastName;
            veterinarian.Email = model.Email;
            veterinarian.PhoneNumber = model.PhoneNumber;
            veterinarian.Specialization = model.Specialization;
            veterinarian.WorkingDays = model.WorkingDays;
            veterinarian.StartTime = model.StartTime;
            veterinarian.EndTime = model.EndTime;
            veterinarian.ClinicId = model.ClinicId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Veteriner bilgileri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var veterinarian = await _context.Veterinarians
                .FindAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.VeterinarianId == id);

            bool hasNotes = await _context.VetNotes
                .AnyAsync(n => n.VeterinarianId == id);

            if (hasAppointments || hasNotes)
            {
                TempData["ErrorMessage"] =
                    "Bu veterinere bağlı randevu veya muayene notu bulunduğu için silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.Veterinarians.Remove(veterinarian);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Veteriner kaydı silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
