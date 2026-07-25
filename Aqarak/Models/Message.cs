using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Message
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int ConversationId { get; set; }

    [ForeignKey(nameof(ConversationId))]
    public Conversation Conversation { get; set; }
     
    [Required]
    public string SenderId { get; set; }

    [ForeignKey(nameof(SenderId))]
    public ApplicationUser Sender { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Content { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; } = false;
}