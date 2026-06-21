using Microsoft.AspNetCore.Mvc;
using Oravana.Application.Common;
using Oravana.Application.DTOs.Services;
using Oravana.Application.Interfaces;

namespace Oravana.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly IServiceRepository _serviceRepository;

    public ServicesController(IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var services = await _serviceRepository.GetAllAsync();

        var result = services.Select(s => new ServiceDto
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            Icon = s.Icon
        }).ToList();

        return Ok(ApiResponse<List<ServiceDto>>.Ok(result));
    }
}