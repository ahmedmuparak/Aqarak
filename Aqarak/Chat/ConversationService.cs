using Aqarak.Chat;
using Aqarak.ViewModel;

public class ConversationService : IConversationService
{
    private readonly IConversationRepository _conversationRepository;

    public ConversationService(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<int> CreateOrGetConversationAsync(int propertyId, string customerId)
    {
        var conversation = await _conversationRepository
            .GetConversationAsync(propertyId, customerId);

        if (conversation != null)
            return conversation.Id;

        var ownerId = await _conversationRepository
            .GetOwnerIdByPropertyAsync(propertyId);

        conversation = new Conversation
        {
            PropertyId = propertyId,
            CustomerId = customerId,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow
        };

        await _conversationRepository.AddAsync(conversation);
        await _conversationRepository.SaveAsync();

        return conversation.Id;
    }

    public async Task<ConversationViewModel?> GetConversationAsync(int conversationId, string currentUserId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(conversationId);

        if (conversation == null)
            return null;

        var receiverName = conversation.OwnerId == currentUserId
            ? conversation.Customer.FullName
            : conversation.Owner.FullName;

        return new ConversationViewModel
        {
            ConversationId = conversation.Id,

            ReceiverName = receiverName,

            Messages = conversation.Messages
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageViewModel
                {
                    Id = m.Id,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    SentAt = m.SentAt,

                    // أهم سطر
                    IsMine = m.SenderId == currentUserId

                }).ToList()
        };
    }

    public async Task<IEnumerable<ConversationViewModel>> GetUserConversationsAsync(string userId)
    {
        var conversations = await _conversationRepository
            .GetUserConversationsAsync(userId);

        return conversations.Select(c => new ConversationViewModel
        {
            ConversationId = c.Id,
            ReceiverName = c.CustomerId == userId
                ? c.Owner.FullName
                : c.Customer.FullName
        });
    }
}