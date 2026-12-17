


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;
using VeterinerKlinikTakip.Services;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AppointmentService _appointmentService;
        public AppointmentController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        AppointmentService appointmentService)
        {
            _context = context;
            _userManager = userManager;
            _appointmentService = appointmentService;
        }

        // Kullanıcının rolüne göre randevuları listele.
        public async Task<IActionResult> Index()
        {
            var query = _context.Appointments
                .Include(a => a.Pet)
                    .ThenInclude(p => p.Owner)
                .Include(a => a.Veterinarian)
                .Include(a => a.ClinicService)
                .Include(a => a.VetNotes)
                .AsQueryable();

            if (User.IsInRole(ApplicationRoles.Member))
            {
                string userId = _userManager.GetUserId(User)!;

                query = query.Where(
                    a => a.Pet.Owner.IdentityUserId == userId
                );
            }
            else if (User.IsInRole(ApplicationRoles.Veterinarian))
            {
                string? email = User.Identity?.Name;

                query = query.Where(
                    a => a.Veterinarian.Email == email
                );
            }
            else if (!User.IsInRole(ApplicationRoles.Admin))
            {
                return Forbid();
            }

            var appointments = await query
                .OrderBy(a => a.AppointmentDate)
                .AsNoTracking()
                .ToListAsync();

            return View(appointments);
        }

        // Üye için randevu oluşturma sayfası.
        [HttpGet]
        [Authorize(Roles = ApplicationRoles.Member)]
        public async Task<IActionResult> Create()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return RedirectToAction("Create", "Owner");
            }

            await LoadBookingOptionsAsync(owner.Id);

            return View(new AppointmentFormViewModel
            {
                AppointmentDate = DateTime.Now.AddDays(1)
            });
        }

        // Randevu oluştur.
        [HttpPost]
        [Authorize(Roles = ApplicationRoles.Member)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    AppointmentFormViewModel model)
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return RedirectToAction("Create", "Owner");
            }

            if (!ModelState.IsValid)
            {
                await LoadBookingOptionsAsync(owner.Id, model);
                return View(model);
            }

            var result = await _appointmentService.CreateForOwnerAsync(
                owner.Id,
                model.PetId,
                model.VeterinarianId,
                model.ClinicServiceId,
                model.AppointmentDate,
                model.Reason
            );

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);

                await LoadBookingOptionsAsync(owner.Id, model);

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // Admin randevu düzenleme sayfası.
        [HttpGet]
        [Authorize(Roles = ApplicationRoles.Admin)]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            var model = new AppointmentFormViewModel
            {
                PetId = appointment.PetId,
                VeterinarianId = appointment.VeterinarianId,
                ClinicServiceId = appointment.ClinicServiceId,
                AppointmentDate = appointment.AppointmentDate,
                Reason = appointment.Reason
            };

            await LoadBookingOptionsAsync(appointment.Pet.OwnerId, model);

            return View("Edit", model);
        }

        // Admin randevu düzenleme işlemi.
        [HttpPost]
        [Authorize(Roles = ApplicationRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            AppointmentFormViewModel model)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Pet)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            var ownerId = appointment.Pet.OwnerId;

            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == model.PetId && p.OwnerId == ownerId);

            var veterinarian = await _context.Veterinarians
                .FirstOrDefaultAsync(v => v.Id == model.VeterinarianId);

            var service = await _context.ClinicServices
                .FirstOrDefaultAsync(s => s.Id == model.ClinicServiceId);

            if (pet == null || veterinarian == null || service == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Seçilen hayvan, veteriner veya hizmet bulunamadı."
                );
            }

            if (model.AppointmentDate <= DateTime.Now)
            {
                ModelState.AddModelError(
                    nameof(model.AppointmentDate),
                    "Randevu tarihi gelecekte olmalıdır."
                );
            }

            if (veterinarian != null && service != null)
            {
                if (veterinarian.ClinicId != service.ClinicId)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Veteriner ve hizmet aynı kliniğe ait olmalıdır."
                    );
                }

                string day = ((int)model.AppointmentDate.DayOfWeek).ToString();

                var days = veterinarian.WorkingDays.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );

                bool validStart = TimeSpan.TryParse(
                    veterinarian.StartTime,
                    out var startTime);

                bool validEnd = TimeSpan.TryParse(
                    veterinarian.EndTime,
                    out var endTime);

                var requestedEnd = model.AppointmentDate.TimeOfDay
                    .Add(TimeSpan.FromMinutes(service.DurationMinutes));

                if (!days.Contains(day) ||
                    !validStart ||
                    !validEnd ||
                    model.AppointmentDate.TimeOfDay < startTime ||
                    requestedEnd > endTime)
                {
                    ModelState.AddModelError(
                        nameof(model.AppointmentDate),
                        "Randevu veterinerin çalışma saatlerine uygun değil."
                    );
                }

                // Düzenlenen randevu dışındaki randevularla çakışmayı kontrol et.
                var dayStart = model.AppointmentDate.Date;
                var dayEnd = dayStart.AddDays(1);

                var existing = await _context.Appointments
                    .Include(a => a.ClinicService)
                    .Where(a =>
                        a.Id != id &&
                        a.VeterinarianId == veterinarian.Id &&
                        a.AppointmentDate >= dayStart &&
                        a.AppointmentDate < dayEnd &&
                        (a.Status == AppointmentStatus.Pending ||
                         a.Status == AppointmentStatus.Confirmed ||
                         a.Status == AppointmentStatus.Completed))
                    .ToListAsync();

                foreach (var item in existing)
                {
                    var existingEnd = item.AppointmentDate.AddMinutes(
                        item.ClinicService.DurationMinutes);

                    var requestedEndDate = model.AppointmentDate.AddMinutes(
                        service.DurationMinutes);

                    if (model.AppointmentDate < existingEnd &&
                        requestedEndDate > item.AppointmentDate)
                    {
                        ModelState.AddModelError(
                            nameof(model.AppointmentDate),
                            "Seçilen saat aralığında başka bir randevu bulunuyor."
                        );

                        break;
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadBookingOptionsAsync(ownerId, model);
                return View("Edit", model);
            }

            appointment.PetId = pet!.Id;
            appointment.VeterinarianId = veterinarian!.Id;
            appointment.ClinicServiceId = service!.Id;
            appointment.ClinicId = service.ClinicId;
            appointment.AppointmentDate = model.AppointmentDate;
            appointment.Reason = model.Reason;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Randevu güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Admin yalnızca henüz tamamlanmamış ve not girilmemiş
        // randevuları silebilir.
        [HttpPost]
        [Authorize(Roles = ApplicationRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            bool hasNotes = await _context.VetNotes
                .AnyAsync(n => n.AppointmentId == id);

            if (hasNotes ||
                appointment.Status == AppointmentStatus.Completed)
            {
                TempData["ErrorMessage"] =
                    "Muayene notu bulunan veya tamamlanmış randevu silinemez.";

                return RedirectToAction(nameof(Index));
            }

            _context.Appointments.Remove(appointment);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Randevu silindi.";

            return RedirectToAction(nameof(Index));
        }


        // Admin ve ilgili veteriner randevuyu onaylayabilir.
        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Confirm(int id)
        {
            return ChangeStatusAsync(id, AppointmentStatus.Confirmed);
        }

        // Admin ve ilgili veteriner randevuyu reddedebilir.
        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Reject(int id)
        {
            return ChangeStatusAsync(id, AppointmentStatus.Rejected);
        }

        // Onaylanmış randevu tamamlanabilir.
        [HttpPost]
        [Authorize(Roles = "Admin,Veterinarian")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Complete(int id)
        {
            return ChangeStatusAsync(id, AppointmentStatus.Completed);
        }

        private async Task<IActionResult> ChangeStatusAsync(
            int id,
            AppointmentStatus newStatus)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Veteriner yalnızca kendisine ait randevuyu yönetebilir.
            if (User.IsInRole(ApplicationRoles.Veterinarian) &&
                !string.Equals(
                    appointment.Veterinarian.Email,
                    User.Identity?.Name,
                    StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            bool validTransition =
                (newStatus == AppointmentStatus.Confirmed ||
                 newStatus == AppointmentStatus.Rejected) &&
                appointment.Status == AppointmentStatus.Pending;

            validTransition = validTransition ||
                (newStatus == AppointmentStatus.Completed &&
                 appointment.Status == AppointmentStatus.Confirmed);

            if (!validTransition)
            {
                return BadRequest(
                    "Randevu mevcut durumundan bu duruma geçirilemiyor."
                );
            }

            appointment.Status = newStatus;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Randevu durumu güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadBookingOptionsAsync(
            int ownerId,
            AppointmentFormViewModel? model = null)
        {
            var pets = await _context.Pets
                .Where(p => p.OwnerId == ownerId)
                .OrderBy(p => p.Name)
                .ToListAsync();

            var veterinarians = await _context.Veterinarians
                .OrderBy(v => v.FirstName)
                .Select(v => new
                {
                    v.Id,
                    DisplayName = v.FirstName + " " + v.LastName
                })
                .ToListAsync();

            var services = await _context.ClinicServices
                .OrderBy(s => s.Name)
                .Select(s => new
                {
                    s.Id,
                    DisplayName = s.Name + " - " + s.Price + " TL"
                })
                .ToListAsync();

            ViewBag.Pets = new SelectList(
                pets, "Id", "Name", model?.PetId);

            ViewBag.Veterinarians = new SelectList(
                veterinarians, "Id", "DisplayName", model?.VeterinarianId);

            ViewBag.Services = new SelectList(
                services, "Id", "DisplayName", model?.ClinicServiceId);
        }
    }
}
