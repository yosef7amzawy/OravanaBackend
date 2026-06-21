using Microsoft.EntityFrameworkCore;
using Oravana.Application.Interfaces;
using Oravana.Domain.Entities;
using Oravana.Infrastructure.Data;

namespace Oravana.Infrastructure.Repositories;

public class PortfolioRepository : IPortfolioRepository
{
    private readonly AppDbContext _context;

    public PortfolioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PortfolioItem>> GetAllAsync()
    {
        return await _context.PortfolioItems
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}