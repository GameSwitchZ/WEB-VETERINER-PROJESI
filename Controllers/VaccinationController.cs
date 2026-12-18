

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;
using VeterinerKlinikTakip.Services;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize]
    public class VaccinationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        private readonly VaccinationService _vaccinationService;
        public VaccinationController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        VaccinationService vaccinationService)
        {
            _context = context;
            _userManager = userManager;
            _vaccinationService = vaccinationService;
        }

        // Admin ve veterinerlerin erişebildiği hayvan listesi.
        [Authorize(Roles = "Admin,Veterinarian")]
        public async Task<IActionResult> Pets()
        {
            var query = _context.Pets
                .Include(p => p.Owner)
                .AsNoTracking()
                .AsQueryable();

            // Veteriner yalnızca kendisiyle ilişkili hayvanları görebilir.
            if (User.IsInRole(ApplicationRoles.Veterinarian))
            {
                string? email = User.Identity?.Name;

                query = query.Where(p =>
                    _context.Appointments.Any(a =>
                        a.PetId == p.Id &&
                        a.Veterinarian.Email == email
                    )
                );
            }

            var pets = await query
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(pets);
        }

        public async Task<IActionResult> Index(int petId)
        {
            var pet = await GetAccessiblePetAsync(petId);

            if (pet == null)
            {
                return NotFound();
            }

            var records = await _vaccinationService.GetScheduleAsync(petId);

            ViewBag.PetName = pet.Name;
            ViewBag.PetId = pet.Id;
            ViewBag.CanManage =
                User.IsInRole(ApplicationRoles.Admin) ||
                User.IsInRole(ApplicationRoles.Veterinarian);

            return View(records);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Veterinarian")]
        public async Task<IActionResult> Create(int petId)
        {
            var pet = await GetAccessiblePetAsync(petId);

            if (pet == null)
            {
                return NotFound();
            }

            ViewBag.PetName = pet.Name;

            return View("Form", new VaccinationRecordFormViewModel
            {
                PetId = petId,
                AdministeredAt = DateTime.Today
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VaccinationRecordFormViewModel model)
        {
            var pet = await GetAccessiblePetAsync(model.PetId);

            if (pet == null)
            {
                return NotFound();
            }

            if (model.NextDueAt.HasValue &&
                model.NextDueAt.Value.Date < model.AdministeredAt.Date)
            {
                ModelState.AddModelError(
                    nameof(model.NextDueAt),
                    "Sonraki aşı tarihi uygulama tarihinden önce olamaz."
                );
            }

            if (!ModelState.IsValid)
            {
                ViewBag.PetName = pet.Name;
                return View("Form", model);
            }

            var record = new VaccinationRecord
            {
                VaccineName = model.VaccineName,
                AdministeredAt = model.AdministeredAt,
                NextDueAt = model.NextDueAt,
                Notes = model.Notes,
                PetId = pet.Id
            };

            _context.VaccinationRecords.Add(record);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Aşı kaydı oluşturuldu.";

            return RedirectToAction(nameof(Index), new { petId = pet.Id });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Veterinarian")]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.VaccinationRecords
                .FirstOrDefaultAsync(v => v.Id == id);

            if (record == null ||
                await GetAccessiblePetAsync(record.PetId) == null)
            {
                return NotFound();
            }

            var model = new VaccinationRecordFormViewModel
            {
                Id = record.Id,
                PetId = record.PetId,
                VaccineName = record.VaccineName,
                AdministeredAt = record.AdministeredAt,
                NextDueAt = record.NextDueAt,
                Notes = record.Notes
            };

            ViewBag.PetName = (await _context.Pets
                .FindAsync(record.PetId))!.Name;

            return View("Form", model);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            VaccinationRecordFormViewModel model)
        {
            var record = await _context.VaccinationRecords
                .FirstOrDefaultAsync(v => v.Id == id);

            if (record == null ||
                await GetAccessiblePetAsync(record.PetId) == null)
            {
                return NotFound();
            }

            if (model.NextDueAt.HasValue &&
                model.NextDueAt.Value.Date < model.AdministeredAt.Date)
            {
                ModelState.AddModelError(
                    nameof(model.NextDueAt),
                    "Sonraki aşı tarihi uygulama tarihinden önce olamaz."
                );
            }

            if (!ModelState.IsValid)
            {
                ViewBag.PetName = (await _context.Pets
                    .FindAsync(record.PetId))!.Name;

                return View("Form", model);
            }

            record.VaccineName = model.VaccineName;
            record.AdministeredAt = model.AdministeredAt;
            record.NextDueAt = model.NextDueAt;
            record.Notes = model.Notes;

            // PetId kullanıcıdan alınmaz; mevcut kayıt korunur.

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Aşı kaydı güncellendi.";

            return RedirectToAction(nameof(Index), new
            {
                petId = record.PetId
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.VaccinationRecords
                .FirstOrDefaultAsync(v => v.Id == id);

            if (record == null ||
                await GetAccessiblePetAsync(record.PetId) == null)
            {
                return NotFound();
            }

            int petId = record.PetId;

            _context.VaccinationRecords.Remove(record);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Aşı kaydı silindi.";

            return RedirectToAction(nameof(Index), new { petId });
        }

        private async Task<Pet?> GetAccessiblePetAsync(int petId)
        {
            var pet = await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == petId);

            if (pet == null)
            {
                return null;
            }

            if (User.IsInRole(ApplicationRoles.Admin))
            {
                return pet;
            }

            if (User.IsInRole(ApplicationRoles.Member))
            {
                string userId = _userManager.GetUserId(User)!;

                return pet.Owner.IdentityUserId == userId
                    ? pet
                    : null;
            }

            if (User.IsInRole(ApplicationRoles.Veterinarian))
            {
                string? email = User.Identity?.Name;

                bool hasAppointment = await _context.Appointments
                    .AnyAsync(a =>
                        a.PetId == petId &&
                        a.Veterinarian.Email == email);

                return hasAppointment ? pet : null;
            }

            return null;
        }
    }
}
