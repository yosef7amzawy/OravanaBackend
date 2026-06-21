using Oravana.Application.Interfaces;
using Oravana.Domain.Entities;
using Oravana.Infrastructure.Data;

namespace Oravana.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly AppDbContext _context;

    public ContactRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ContactMessage> CreateAsync(ContactMessage message)
    {
        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }
}