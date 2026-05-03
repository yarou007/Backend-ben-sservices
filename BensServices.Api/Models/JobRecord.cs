namespace BensServices.Api.Models;

public class JobRecord
{
    public string Id { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public string Urgency { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? AssignedProviderId { get; set; }
    public DateTime CreatedAt { get; set; }
}

