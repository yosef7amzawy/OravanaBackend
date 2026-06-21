using Oravana.Domain.Entities;

namespace Oravana.Application.Interfaces;

public interface IServiceRepository
{
    Task<List<Service>> GetAllAsync();
}