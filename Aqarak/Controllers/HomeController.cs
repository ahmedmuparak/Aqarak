using Aqarak.Models;
using Aqarak.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace Aqarak.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(
            int? GovernorateId,
            int? CategoryId,
            decimal? MinPrice,
            decimal? MaxPrice)
        {
            var query = _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Governorate)
                .AsQueryable();

            if (GovernorateId.HasValue)
                query = query.Where(p => p.GovernorateId == GovernorateId);

            if (CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == CategoryId);

            if (MinPrice.HasValue)
                query = query.Where(p => p.Price >= MinPrice);

            if (MaxPrice.HasValue)
                query = query.Where(p => p.Price <= MaxPrice);

            var properties = query.ToList();

            List<int> favoritePropertyIds = new List<int>();
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                favoritePropertyIds = _context.FavoriteLists
                                        .Where(f => f.UserId == userId)
                                        .Select(f => f.PropertyId)
                                        .ToList();
            }

            var model = new PropertyFilterViewModel
            {
                GovernorateId = GovernorateId,
                CategoryId = CategoryId,
                MinPrice = MinPrice,
                MaxPrice = MaxPrice,
                Governorates = _context.Governorates.ToList(),
                Categories = _context.Categories.ToList(),
                Properties = properties,
                FavoritePropertyIds = favoritePropertyIds 
            };

            return View(model);
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
