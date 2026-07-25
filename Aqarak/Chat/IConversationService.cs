using Aqarak.ViewModel;

namespace Aqarak.Chat
{
    public interface IConversationService
    {
        Task<int> CreateOrGetConversationAsync(
            int propertyId,
            string customerId);

        Task<ConversationViewModel?> GetConversationAsync(int conversationId, string currentUserId);

        Task<IEnumerable<ConversationViewModel>> GetUserConversationsAsync(string userId);
    }
}
