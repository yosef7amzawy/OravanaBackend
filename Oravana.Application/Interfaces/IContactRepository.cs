using Oravana.Domain.Entities;

namespace Oravana.Application.Interfaces;

public interface IContactRepository
{
    Task<ContactMessage> CreateAsync(ContactMessage message);
}