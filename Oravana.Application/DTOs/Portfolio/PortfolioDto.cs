namespace Oravana.Application.DTOs.Portfolio;

public class PortfolioDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string? ClientName { get; set; }
}