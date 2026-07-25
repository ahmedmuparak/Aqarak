using Aqarak.Chat;
using Microsoft.EntityFrameworkCore;

public class ConversationRepository : IConversationRepository
{
    private readonly ApplicationDbContext _context;

    public ConversationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetByIdAsync(int id)
    {
        return await _context.Conversations
            .Include(c => c.Owner)
            .Include(c => c.Customer)
            .Include(c => c.Messages)
            .ThenInclude(m => m.Sender)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Conversation?> GetConversationAsync(int propertyId, string customerId)
    {
        return await _context.Conversations
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c =>
                c.PropertyId == propertyId &&
                c.CustomerId == customerId);
    }

    public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId)
    {
        return await _context.Conversations
            .Include(c => c.Owner)
            .Include(c => c.Customer)
            .Include(c => c.Property)
            .Where(c => c.CustomerId == userId || c.OwnerId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<string> GetOwnerIdByPropertyAsync(int propertyId)
    {
        return await _context.Properties
            .Where(p => p.Id == propertyId)
            .Select(p => p.UserId)
            .FirstAsync();
    }

    public async Task AddAsync(Conversation conversation)
    {
        await _context.Conversations.AddAsync(conversation);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}