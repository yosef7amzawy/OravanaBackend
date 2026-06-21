using Microsoft.EntityFrameworkCore;
using Oravana.Application.Interfaces;
using Oravana.Domain.Entities;
using Oravana.Infrastructure.Data;

namespace Oravana.Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly AppDbContext _context;

    public ServiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Service>> GetAllAsync()
    {
        return await _context.Services
            .Where(s => s.IsActive)
            .ToListAsync();
    }
}