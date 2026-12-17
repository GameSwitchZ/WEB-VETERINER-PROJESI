

using Microsoft.EntityFrameworkCore;
using System.Globalization;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Dtos;
using VeterinerKlinikTakip.Models;

namespace VeterinerKlinikTakip.Services
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Bir hizmet ve tarih için uygun randevu saatlerini getir.
        public async Task<List<AvailableSlotDto>?> GetAvailableSlotsAsync(
            int serviceId,
            DateOnly date)
        {
            var service = await _context.ClinicServices
                .Include(s => s.Clinic)
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (service == null)
            {
                return null;
            }

            var veterinarians = await _context.Veterinarians
                .Where(v => v.ClinicId == service.ClinicId)
                .OrderBy(v => v.FirstName)
                .ToListAsync();

            var slots = new List<AvailableSlotDto>();

            foreach (var veterinarian in veterinarians)
            {
                string selectedDay =
                    ((int)date.DayOfWeek).ToString();

                var workingDays = veterinarian.WorkingDays.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );

                if (!workingDays.Contains(selectedDay))
                {
                    continue;
                }

                bool validStart = TimeSpan.TryParse(
                    veterinarian.StartTime,
                    CultureInfo.InvariantCulture,
                    out var startTime);

                bool validEnd = TimeSpan.TryParse(
                    veterinarian.EndTime,
                    CultureInfo.InvariantCulture,
                    out var endTime);

                if (!validStart || !validEnd || startTime >= endTime)
                {
                    continue;
                }

                var dayStart = date.ToDateTime(TimeOnly.MinValue);
                var dayEnd = dayStart.AddDays(1);

                var appointments = await _context.Appointments
                    .Include(a => a.ClinicService)
                    .Where(a =>
                        a.VeterinarianId == veterinarian.Id &&
                        a.AppointmentDate >= dayStart &&
                        a.AppointmentDate < dayEnd &&
                        (a.Status == AppointmentStatus.Pending ||
                         a.Status == AppointmentStatus.Confirmed ||
                         a.Status == AppointmentStatus.Completed))
                    .ToListAsync();

                var duration = TimeSpan.FromMinutes(
                    service.DurationMinutes);

                // Hizmet süresi kadar aralıklarla uygun saatleri kontrol et.
                for (var currentTime = startTime;
                     currentTime + duration <= endTime;
                     currentTime += duration)
                {
                    var slotStart = date.ToDateTime(
                        TimeOnly.FromTimeSpan(currentTime));

                    var slotEnd = slotStart.Add(duration);

                    bool hasConflict = appointments.Any(a =>
                    {
                        var existingEnd = a.AppointmentDate.AddMinutes(
                            a.ClinicService.DurationMinutes);

                        return slotStart < existingEnd &&
                               slotEnd > a.AppointmentDate;
                    });

                    if (!hasConflict)
                    {
                        slots.Add(new AvailableSlotDto
                        {
                            VeterinarianId = veterinarian.Id,
                            VeterinarianName =
                                veterinarian.FirstName + " " +
                                veterinarian.LastName,
                            AppointmentDate = slotStart,
                            DurationMinutes = service.DurationMinutes,
                            Price = service.Price,
                            ClinicName = service.Clinic.Name
                        });
                    }
                }
            }

            return slots;
        }

        // Üye için randevu oluştur.
        // MVC ve MCP aynı metodu kullanır.
        public async Task<(bool Success, string Message, int? AppointmentId)>
            CreateForOwnerAsync(
                int ownerId,
                int petId,
                int veterinarianId,
                int serviceId,
                DateTime appointmentDate,
                string? reason)
        {
            if (appointmentDate <= DateTime.Now)
            {
                return (false, "Randevu tarihi gelecekte olmalıdır.", null);
            }

            var pet = await _context.Pets
                .FirstOrDefaultAsync(p =>
                    p.Id == petId &&
                    p.OwnerId == ownerId);

            if (pet == null)
            {
                return (false, "Evcil hayvan bulunamadı.", null);
            }

            var veterinarian = await _context.Veterinarians
                .FirstOrDefaultAsync(v => v.Id == veterinarianId);

            if (veterinarian == null)
            {
                return (false, "Veteriner bulunamadı.", null);
            }

            var service = await _context.ClinicServices
                .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (service == null)
            {
                return (false, "Hizmet bulunamadı.", null);
            }

            if (veterinarian.ClinicId != service.ClinicId)
            {
                return (false,
                    "Veteriner ve hizmet aynı kliniğe ait olmalıdır.",
                    null);
            }

            string selectedDay =
                ((int)appointmentDate.DayOfWeek).ToString();

            var workingDays = veterinarian.WorkingDays.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries
            );

            if (!workingDays.Contains(selectedDay))
            {
                return (false, "Veteriner bu gün çalışmıyor.", null);
            }

            bool validStart = TimeSpan.TryParse(
                veterinarian.StartTime,
                CultureInfo.InvariantCulture,
                out var startTime);

            bool validEnd = TimeSpan.TryParse(
                veterinarian.EndTime,
                CultureInfo.InvariantCulture,
                out var endTime);

            if (!validStart || !validEnd)
            {
                return (false, "Veteriner çalışma saatleri geçersiz.", null);
            }

            var appointmentEnd = appointmentDate.TimeOfDay.Add(
                TimeSpan.FromMinutes(service.DurationMinutes));

            if (appointmentDate.TimeOfDay < startTime ||
                appointmentEnd > endTime)
            {
                return (false,
                    "Randevu veterinerin çalışma saatlerinin dışında.",
                    null);
            }

            var dayStart = appointmentDate.Date;
            var dayEnd = dayStart.AddDays(1);

            var existingAppointments = await _context.Appointments
                .Include(a => a.ClinicService)
                .Where(a =>
                    a.VeterinarianId == veterinarianId &&
                    a.AppointmentDate >= dayStart &&
                    a.AppointmentDate < dayEnd &&
                    (a.Status == AppointmentStatus.Pending ||
                     a.Status == AppointmentStatus.Confirmed ||
                     a.Status == AppointmentStatus.Completed))
                .ToListAsync();

            foreach (var existing in existingAppointments)
            {
                var existingEnd = existing.AppointmentDate.AddMinutes(
                    existing.ClinicService.DurationMinutes);

                var requestedEnd = appointmentDate.AddMinutes(
                    service.DurationMinutes);

                if (appointmentDate < existingEnd &&
                    requestedEnd > existing.AppointmentDate)
                {
                    return (false,
                        "Seçilen saat aralığında başka bir randevu bulunuyor.",
                        null);
                }
            }

            var appointment = new Appointment
            {
                AppointmentDate = appointmentDate,
                Reason = reason,
                Status = AppointmentStatus.Pending,
                PetId = pet.Id,
                VeterinarianId = veterinarian.Id,
                ClinicServiceId = service.Id,
                ClinicId = service.ClinicId
            };

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            return (true, "Randevu talebi oluşturuldu.",
                appointment.Id);
        }
    }
}
