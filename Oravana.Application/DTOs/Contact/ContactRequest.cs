using System.ComponentModel.DataAnnotations;

namespace Oravana.Application.DTOs.Contact;

public class ContactRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Company { get; set; }

    [Required]
    public string ProjectType { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    public string Message { get; set; } = string.Empty;
}