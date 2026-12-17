
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikTakip.Dtos;
using VeterinerKlinikTakip.Services;

namespace VeterinerKlinikTakip.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    [Authorize]
    public class AppointmentsApiController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsApiController(
            AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // GET: /api/appointments/available?serviceId=1&date=2026-12-18
        [HttpGet("available")]
        [ProducesResponseType(typeof(List<AvailableSlotDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery] int serviceId,
            [FromQuery] DateOnly date)
        {
            if (serviceId <= 0)
            {
                return BadRequest(new
                {
                    message = "Geçerli bir hizmet ID giriniz."
                });
            }

            var slots = await _appointmentService.GetAvailableSlotsAsync(
                serviceId,
                date
            );

            if (slots == null)
            {
                return NotFound(new
                {
                    message = "Hizmet bulunamadı."
                });
            }

            return Ok(slots);
        }
    }
}
