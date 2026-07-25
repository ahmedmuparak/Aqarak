using Aqarak.ViewModel;
namespace Aqarak.Chat
{
    public interface IMessageService
    {
        Task SendMessageAsync(
            int conversationId,
            string senderId,
            string content);

        Task<IEnumerable<MessageViewModel>> GetMessagesAsync(int conversationId);
    }
}
