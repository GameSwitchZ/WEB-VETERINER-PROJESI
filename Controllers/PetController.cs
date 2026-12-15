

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
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PetController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Kullanıcının kendi evcil hayvanlarını listele.
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return RedirectToAction("Create", "Owner");
            }

            var pets = await _context.Pets
                .Where(p => p.OwnerId == owner.Id)
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(pets);
        }

        // Hayvan detayını görüntüle.
        public async Task<IActionResult> Details(int id)
        {
            string userId = _userManager.GetUserId(User)!;

            var pet = await GetOwnedPetAsync(id, userId);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // Yeni hayvan ekleme sayfası.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string userId = _userManager.GetUserId(User)!;

            var ownerExists = await _context.Owners
                .AnyAsync(o => o.IdentityUserId == userId);

            if (!ownerExists)
            {
                return RedirectToAction("Create", "Owner");
            }

            return View(new PetFormViewModel());
        }

        // Yeni hayvan kaydet.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetFormViewModel model)
        {
            string userId = _userManager.GetUserId(User)!;

            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == userId);

            if (owner == null)
            {
                return RedirectToAction("Create", "Owner");
            }

            if (model.DateOfBirth.HasValue &&
                model.DateOfBirth.Value.Date > DateTime.Today) //Geleceğin evcil hayvanı(!)
            {
                ModelState.AddModelError(
                    nameof(model.DateOfBirth),
                    "Doğum tarihi gelecekte olamaz."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var pet = new Pet
            {
                Name = model.Name,
                Species = model.Species,
                Breed = model.Breed,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                WeightKg = model.WeightKg,
                OwnerId = owner.Id
            };

            _context.Pets.Add(pet);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Evcil hayvan başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        // Hayvan düzenleme sayfası.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string userId = _userManager.GetUserId(User)!;

            var pet = await GetOwnedPetAsync(id, userId);

            if (pet == null)
            {
                return NotFound();
            }

            var model = new PetFormViewModel
            {
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                DateOfBirth = pet.DateOfBirth,
                Gender = pet.Gender,
                WeightKg = pet.WeightKg
            };

            return View(model);
        }

        // Hayvan güncelleme işlemi.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            PetFormViewModel model)
        {
            string userId = _userManager.GetUserId(User)!;

            var pet = await GetOwnedPetAsync(id, userId);

            if (pet == null)
            {
                return NotFound();
            }

            if (model.DateOfBirth.HasValue &&
                model.DateOfBirth.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.DateOfBirth),
                    "Doğum tarihi gelecekte olamaz."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            pet.Name = model.Name;
            pet.Species = model.Species;
            pet.Breed = model.Breed;
            pet.DateOfBirth = model.DateOfBirth;
            pet.Gender = model.Gender;
            pet.WeightKg = model.WeightKg;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Evcil hayvan bilgileri güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Silme onay sayfası.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            string userId = _userManager.GetUserId(User)!;

            var pet = await GetOwnedPetAsync(id, userId);

            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // Hayvanı sil.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string userId = _userManager.GetUserId(User)!;

            var pet = await GetOwnedPetAsync(id, userId);

            if (pet == null)
            {
                return NotFound();
            }

            _context.Pets.Remove(pet);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Evcil hayvan kaydı silindi.";

            return RedirectToAction(nameof(Index));
        }

        // Yalnızca giriş yapan kullanıcının hayvanlarını döndür.
        private async Task<Pet?> GetOwnedPetAsync(int petId, string userId)
        {
            return await _context.Pets
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(
                    p => p.Id == petId &&
                         p.Owner.IdentityUserId == userId
                );
        }
    }
}
