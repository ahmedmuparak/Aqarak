namespace Aqarak.Chat
{
    public interface IConversationRepository
    {
        Task<Conversation?> GetByIdAsync(int id);

        Task<Conversation?> GetConversationAsync(int propertyId, string customerId);

        Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId);

        Task<string> GetOwnerIdByPropertyAsync(int propertyId);

        Task AddAsync(Conversation conversation);

        Task SaveAsync();
    }
}
