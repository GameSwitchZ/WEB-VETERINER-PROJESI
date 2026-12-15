
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;
using VeterinerKlinikTakip.ViewModels;

namespace VeterinerKlinikTakip.Controllers
{
    [Authorize(Roles = ApplicationRoles.Member)]
    public class OwnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public OwnerController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Kullanıcının kendi profilini görüntüle.
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return RedirectToAction(nameof(Create));
            }

            return View(owner);
        }

        // Profil oluşturma sayfası.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string userId = _userManager.GetUserId(User)!;

            var existingOwner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (existingOwner != null)
            {
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);

            var model = new OwnerProfileViewModel
            {
                Email = user?.Email ?? string.Empty
            };

            return View(model);
        }

        // Profil oluşturma işlemi.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OwnerProfileViewModel model)
        {
            string userId = _userManager.GetUserId(User)!;

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Challenge();
            }

            var existingOwner = await _context.Owners
                .AnyAsync(o => o.IdentityUserId == userId);

            if (existingOwner)
            {
                return RedirectToAction(nameof(Index));
            }

            model.Email = user.Email ?? string.Empty;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var owner = new Owner
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                IdentityUserId = user.Id
            };

            _context.Owners.Add(owner);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profiliniz başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        // Profil düzenleme sayfası.
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return NotFound();
            }

            var model = new OwnerProfileViewModel
            {
                FirstName = owner.FirstName,
                LastName = owner.LastName,
                Email = owner.Email,
                PhoneNumber = owner.PhoneNumber,
                Address = owner.Address
            };

            return View(model);
        }

        // Profil güncelleme işlemi.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(OwnerProfileViewModel model)
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.Email = owner.Email;
                return View(model);
            }

            owner.FirstName = model.FirstName;
            owner.LastName = model.LastName;
            owner.PhoneNumber = model.PhoneNumber;
            owner.Address = model.Address;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profiliniz güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Profil silme onay sayfası.
        [HttpGet]
        public async Task<IActionResult> Delete()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .Include(o => o.Pets)
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return NotFound();
            }

            return View(owner);
        }

        // Profil silme işlemi.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return NotFound();
            }

            _context.Owners.Remove(owner);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profiliniz silindi.";

            return RedirectToAction("Index", "Home");
        }
    }
}
