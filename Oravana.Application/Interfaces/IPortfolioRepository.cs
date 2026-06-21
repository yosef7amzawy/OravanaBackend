using Oravana.Domain.Entities;

namespace Oravana.Application.Interfaces;

public interface IPortfolioRepository
{
    Task<List<PortfolioItem>> GetAllAsync();
}