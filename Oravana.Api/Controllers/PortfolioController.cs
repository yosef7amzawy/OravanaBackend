using Microsoft.AspNetCore.Mvc;
using Oravana.Application.Common;
using Oravana.Application.DTOs.Portfolio;
using Oravana.Application.Interfaces;

namespace Oravana.Api.Controllers;

[ApiController]
[Route("api/portfolio")]
public class PortfolioController : ControllerBase
{
    private readonly IPortfolioRepository _portfolioRepository;

    public PortfolioController(IPortfolioRepository portfolioRepository)
    {
        _portfolioRepository = portfolioRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _portfolioRepository.GetAllAsync();

        var result = items.Select(p => new PortfolioDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            ImageUrl = p.ImageUrl,
            Category = p.Category,
            ClientName = p.ClientName
        }).ToList();

        return Ok(ApiResponse<List<PortfolioDto>>.Ok(result));
    }
}