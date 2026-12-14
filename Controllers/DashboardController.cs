
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikTakip.Data;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        // Kullanıcıyı rolüne göre kendi paneline yönlendir.
        public IActionResult Index()
        {
            if (User.IsInRole(ApplicationRoles.Admin))
            {
                return RedirectToAction(nameof(Admin));
            }

            if (User.IsInRole(ApplicationRoles.Veterinarian))
            {
                return RedirectToAction(nameof(Veterinarian));
            }

            if (User.IsInRole(ApplicationRoles.Member))
            {
                return RedirectToAction(nameof(Member));
            }

            return Forbid();
        }

        // Yalnızca Admin erişebilir.
        [Authorize(Roles = ApplicationRoles.Admin)]
        public IActionResult Admin()
        {
            return View();
        }

        // Yalnızca Veterinarian erişebilir.
        [Authorize(Roles = ApplicationRoles.Veterinarian)]
        public IActionResult Veterinarian()
        {
            return View();
        }

        // Yalnızca Member erişebilir.
        [Authorize(Roles = ApplicationRoles.Member)]
        public IActionResult Member()
        {
            return View();
        }
    }
}
