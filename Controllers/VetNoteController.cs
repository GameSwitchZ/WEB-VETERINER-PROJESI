

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize(Roles = "Admin,Veterinarian")]
    public class VetNoteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VetNoteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var query = _context.VetNotes
                .Include(n => n.Pet)
                .Include(n => n.Veterinarian)
                .Include(n => n.Appointment)
                .AsQueryable();

            if (User.IsInRole(ApplicationRoles.Veterinarian))
            {
                string? email = User.Identity?.Name;

                query = query.Where(
                    n => n.Veterinarian.Email == email
                );
            }

            var notes = await query
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(notes);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int appointmentId)
        {
            var appointment = await GetAccessibleAppointmentAsync(
                appointmentId
            );

            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.Status != AppointmentStatus.Completed)
            {
                return BadRequest(
                    "Yalnızca tamamlanmış randevular için muayene notu girilebilir."
                );
            }

            bool noteExists = await _context.VetNotes
                .AnyAsync(n => n.AppointmentId == appointmentId);

            if (noteExists)
            {
                TempData["ErrorMessage"] =
                    "Bu randevu için daha önce muayene notu girilmiş.";

                return RedirectToAction(nameof(Index));
            }

            return View(new VetNoteFormViewModel
            {
                AppointmentId = appointmentId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VetNoteFormViewModel model)
        {
            var appointment = await GetAccessibleAppointmentAsync(
                model.AppointmentId
            );

            if (appointment == null)
            {
                return NotFound();
            }

            if (appointment.Status != AppointmentStatus.Completed)
            {
                return BadRequest(
                    "Tamamlanmamış randevuya not eklenemez."
                );
            }

            bool noteExists = await _context.VetNotes
                .AnyAsync(n => n.AppointmentId == model.AppointmentId);

            if (noteExists)
            {
                return BadRequest(
                    "Bu randevunun muayene notu zaten mevcut."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var note = new VetNote
            {
                Content = model.Content,
                PetId = appointment.PetId,
                VeterinarianId = appointment.VeterinarianId,
                AppointmentId = appointment.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.VetNotes.Add(note);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Muayene notu başarıyla kaydedildi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<Appointment?> GetAccessibleAppointmentAsync(
            int appointmentId)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Veterinarian)
                .FirstOrDefaultAsync(a => a.Id == appointmentId);

            if (appointment == null)
            {
                return null;
            }

            if (User.IsInRole(ApplicationRoles.Admin))
            {
                return appointment;
            }

            if (User.IsInRole(ApplicationRoles.Veterinarian) &&
                string.Equals(
                    appointment.Veterinarian.Email,
                    User.Identity?.Name,
                    StringComparison.OrdinalIgnoreCase))
            {
                return appointment;
            }

            return null;
        }
    }
}
