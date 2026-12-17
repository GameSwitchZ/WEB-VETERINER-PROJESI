
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Services;

namespace VeterinerKlinikTakip.Mcp
{
    [McpServerToolType]
    [Authorize]
    public class ManusVetMcpTools
    {
        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        // 1. Uygun randevu saatlerini getir.
        [McpServerTool(Name = "get_available_slots")]
        [Description("Seçilen hizmet ve tarih için uygun veterinerleri ve randevu saatlerini listeler.")]
        public static async Task<string> GetAvailableSlots(
            [Description("Hizmet ID değeri")] int serviceId,
            [Description("Tarih, yyyy-MM-dd biçiminde")] string date,
            AppointmentService appointmentService)
        {
            if (serviceId <= 0)
            {
                return "Geçerli bir hizmet ID girilmelidir.";
            }

            if (!DateOnly.TryParseExact(
                date,
                "yyyy-MM-dd",
                out var selectedDate))
            {
                return "Tarih yyyy-MM-dd biçiminde girilmelidir.";
            }

            var slots = await appointmentService.GetAvailableSlotsAsync(
                serviceId,
                selectedDate
            );

            if (slots == null)
            {
                return "Hizmet bulunamadı.";
            }

            return JsonSerializer.Serialize(slots, JsonOptions);
        }

        // 2. Hayvanın aşı takvimini getir.
        [McpServerTool(Name = "get_vaccination_schedule")]
        [Description("Yetkili kullanıcının erişebildiği evcil hayvanın geçmiş ve yaklaşan aşılarını listeler.")]
        public static async Task<string> GetVaccinationSchedule(
            [Description("Evcil hayvan ID değeri")] int petId,
            ClaimsPrincipal? user,
            ApplicationDbContext context,
            VaccinationService vaccinationService)
        {
            if (user?.Identity?.IsAuthenticated != true)
            {
                return "Kullanıcı kimliği doğrulanamadı.";
            }

            var pet = await context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == petId);

            if (pet == null)
            {
                return "Evcil hayvan bulunamadı.";
            }

            bool canAccess = false;

            if (user.IsInRole(ApplicationRoles.Admin))
            {
                canAccess = true;
            }
            else if (user.IsInRole(ApplicationRoles.Member))
            {
                string? userId = user.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                canAccess = pet.Owner.IdentityUserId == userId;
            }
            else if (user.IsInRole(ApplicationRoles.Veterinarian))
            {
                string? email = user.Identity?.Name;

                canAccess = await context.Appointments.AnyAsync(a =>
                    a.PetId == petId &&
                    a.Veterinarian.Email == email);
            }

            if (!canAccess)
            {
                return "Bu evcil hayvanın bilgilerine erişim yetkiniz bulunmuyor.";
            }

            var records = await vaccinationService.GetScheduleAsync(petId);

            var result = records.Select(r => new
            {
                r.VaccineName,
                AdministeredAt = r.AdministeredAt.ToString("yyyy-MM-dd"),
                NextDueAt = r.NextDueAt?.ToString("yyyy-MM-dd"),
                r.Notes
            });

            return JsonSerializer.Serialize(result, JsonOptions);
        }

        // 3. Üye adına yeni randevu oluştur.
        [McpServerTool(Name = "create_appointment")]
        [Authorize(Roles = ApplicationRoles.Member)]
        [Description("Giriş yapmış üyenin kendi evcil hayvanı için bekleyen durumda randevu oluşturur.")]
        public static async Task<string> CreateAppointment(
            [Description("Evcil hayvan ID değeri")] int petId,
            [Description("Veteriner ID değeri")] int veterinarianId,
            [Description("Hizmet ID değeri")] int serviceId,
            [Description("Randevu tarihi ve saati")] DateTime appointmentDate,
            [Description("Randevu nedeni")] string? reason,
            ClaimsPrincipal? user,
            ApplicationDbContext context,
            AppointmentService appointmentService)
        {
            string? userId = user?.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return "Kullanıcı kimliği bulunamadı.";
            }

            var owner = await context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return "Önce üye profilinizi oluşturmalısınız.";
            }

            var result = await appointmentService.CreateForOwnerAsync(
                owner.Id,
                petId,
                veterinarianId,
                serviceId,
                appointmentDate,
                reason
            );

            if (!result.Success)
            {
                return result.Message;
            }

            return $"Randevu talebi başarıyla oluşturuldu. " +
                   $"Randevu ID: {result.AppointmentId}. " +
                   "Durum: Bekliyor.";
        }
    }
}
