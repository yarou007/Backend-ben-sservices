namespace BensServices.Api.Models;

public class PlatformProvider
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public int JobsCompleted { get; set; }
    public decimal Rating { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

