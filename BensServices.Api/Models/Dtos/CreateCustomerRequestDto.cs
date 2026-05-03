namespace BensServices.Api.Models.Dtos;

public class CreateCustomerRequestDto
{
    public string ServiceType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Urgency { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

