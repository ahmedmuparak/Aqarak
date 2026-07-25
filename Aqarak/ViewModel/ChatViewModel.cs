namespace Aqarak.ViewModel
{
    public class ChatViewModel
    {
        public int ConversationId { get; set; }

        public string ReceiverName { get; set; }

        public List<MessageViewModel> Messages { get; set; }
    }
}
