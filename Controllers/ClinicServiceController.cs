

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
    public class ClinicServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClinicServiceController(ApplicationDbContext context)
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
            var services = await _context.ClinicServices
                .Include(s => s.Clinic)
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(services);
        }

        public async Task<IActionResult> Index()
        {
            var services = await _context.ClinicServices
                .Include(s => s.Clinic)
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(services);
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
            return View("Form", new ClinicServiceFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ClinicServiceFormViewModel model)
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

            var service = new ClinicService
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                DurationMinutes = model.DurationMinutes,
                ClinicId = model.ClinicId
            };

            _context.ClinicServices.Add(service);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hizmet başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.ClinicServices.FindAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            await LoadClinicsAsync();

            var model = new ClinicServiceFormViewModel
            {
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                ClinicId = service.ClinicId
            };

            ViewData["FormTitle"] = "Hizmet Düzenle";
            ViewData["FormAction"] = "Edit";
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ClinicServiceFormViewModel model)
        {
            var service = await _context.ClinicServices.FindAsync(id);

            if (service == null)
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
                ViewData["FormTitle"] = "Hizmet Düzenle";
                return View("Form", model);
            }

            service.Name = model.Name;
            service.Description = model.Description;
            service.Price = model.Price;
            service.DurationMinutes = model.DurationMinutes;
            service.ClinicId = model.ClinicId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hizmet bilgileri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.ClinicServices.FindAsync(id);

            if (service == null)
            {
                return NotFound();
            }

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.ClinicServiceId == id);

            if (hasAppointments)
            {
                TempData["ErrorMessage"] =
                    "Bu hizmete bağlı randevular bulunduğu için silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.ClinicServices.Remove(service);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hizmet kaydı silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
