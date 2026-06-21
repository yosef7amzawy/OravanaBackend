using Microsoft.AspNetCore.Mvc;
using Oravana.Application.Common;
using Oravana.Application.DTOs.Contact;
using Oravana.Application.Interfaces;
using Oravana.Domain.Entities;

namespace Oravana.Api.Controllers;

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private readonly IContactRepository _contactRepository;

    public ContactController(IContactRepository contactRepository)
    {
        _contactRepository = contactRepository;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] ContactRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("بيانات غير صحيحة"));

        var message = new ContactMessage
        {
            Name = request.Name,
            Email = request.Email,
            Company = request.Company,
            ProjectType = request.ProjectType,
            Message = request.Message
        };

        var result = await _contactRepository.CreateAsync(message);

        return Ok(ApiResponse<ContactResponse>.Ok(
            new ContactResponse { Id = result.Id },
            "تم استلام رسالتك بنجاح"));
    }
}