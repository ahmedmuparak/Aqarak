using Aqarak.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Aqarak.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> MyFavorites()
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var properties = _context.FavoriteLists
                .Where(f => f.UserId == UserId)
                .Include(f => f.Property)
                    .ThenInclude(p => p.Governorate)
                .Include(f => f.Property)
                    .ThenInclude(p => p.Category)
                .Include(f => f.Property)
                    .ThenInclude(p => p.Images)
                .Select(f => f.Property)
                .ToList();


            return View(properties);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] FavoriteDto model)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, needLogin = true });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorite = await _context.FavoriteLists
                .FirstOrDefaultAsync(f =>
                    f.UserId == userId &&
                    f.PropertyId == model.PropertyId);

            if (favorite == null)
            {
                _context.FavoriteLists.Add(new Favorite
                {
                    UserId = userId,
                    PropertyId = model.PropertyId
                });

                await _context.SaveChangesAsync();

                return Json(new { success = true, isFavorite = true });
            }
            else
            {
                _context.FavoriteLists.Remove(favorite);
                await _context.SaveChangesAsync();

                return Json(new { success = true, isFavorite = false });
            }
        }




        [HttpPost]
        public async Task<IActionResult> Remove(int propertyId)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var fav = await _context.FavoriteLists.FirstOrDefaultAsync(f => f.UserId == UserId && f.PropertyId == propertyId);

            if(fav != null)
            {
                _context.FavoriteLists.Remove(fav);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("MyFavorites");
        }
    }
}
