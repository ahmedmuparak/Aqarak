using Aqarak.Chat;
using Aqarak.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aqarak.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly IConversationService _conversationService;
        private readonly IMessageService _messageService;

        public ChatController(
            IConversationService conversationService,
            IMessageService messageService)
        {
            _conversationService = conversationService;
            _messageService = messageService;
        }

        // إنشاء أو فتح المحادثة
        public async Task<IActionResult> Open(int propertyId)
        {
            var customerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (customerId == null)
                return Unauthorized();

            var conversationId = await _conversationService
                .CreateOrGetConversationAsync(propertyId, customerId);

            return RedirectToAction(nameof(Index), new { conversationId });
        }

        // صفحة الشات
        public async Task<IActionResult> Index(int conversationId)
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var conversation = await _conversationService
                .GetConversationAsync(conversationId, currentUserId!);

            if (conversation == null)
                return NotFound();

            return View(conversation);
        }

        [HttpPost]
        public async Task<IActionResult> Send([FromBody] SendMessageViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var senderId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            await _messageService.SendMessageAsync(
                model.ConversationId,
                senderId!,
                model.Content);

            return Ok();
        }
    }
}