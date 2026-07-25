using Aqarak.Hubs;
using Aqarak.ViewModel;
using Microsoft.AspNetCore.SignalR;

namespace Aqarak.Chat
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IHubContext<ChatHub> _hubContext;

        public MessageService(
            IMessageRepository messageRepository,
            IHubContext<ChatHub> hubContext)
        {
            _messageRepository = messageRepository;
            _hubContext = hubContext;
        }

        public async Task SendMessageAsync(
            int conversationId,
            string senderId,
            string content)
        {
            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = senderId,
                Content = content,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _messageRepository.AddAsync(message);
            await _messageRepository.SaveAsync();

            await _hubContext.Clients
.Group($"Conversation-{conversationId}")
.SendAsync(
    "ReceiveMessage",
    new
    {
        SenderId = senderId,
        Content = content,
        Time = DateTime.Now.ToString("HH:mm")
    });
        }

        public async Task<IEnumerable<MessageViewModel>> GetMessagesAsync(int conversationId)
        {
            var messages = await _messageRepository
                .GetConversationMessagesAsync(conversationId);

            return messages.Select(m => new MessageViewModel
            {
                Id = m.Id,
                SenderId = m.SenderId,
                Content = m.Content,
                SentAt = m.SentAt
            });
        }
    }
}
