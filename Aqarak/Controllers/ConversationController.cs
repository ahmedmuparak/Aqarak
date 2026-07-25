using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;


namespace Aqarak.Controllers
{

    [Authorize]
    public class ConversationController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ApplicationDbContext context;

        public ConversationController(UserManager<ApplicationUser> userManager ,ApplicationDbContext context)
        {
            this.userManager = userManager;
            this.context = context;
        }
        public async Task<IActionResult> Index()
        {
            var userId = userManager.GetUserId(User);

            
            var conversations = await context.Conversations
                .Include(c => c.Property)
                    .ThenInclude(p => p.Images)
                .Include(c => c.Owner)
                .Include(c => c.Customer)
                .Where(c => c.CustomerId == userId || c.OwnerId == userId)
                .Include(c => c.Messages)
                .ToListAsync();

            return View(conversations);
        }
    }
}
