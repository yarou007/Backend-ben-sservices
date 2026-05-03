using BensServices.Api.Models;

namespace BensServices.Api.Services;

public class InMemoryPlatformStore
{
    private readonly List<PlatformRequest> _requests = new();
    private readonly List<PlatformProvider> _providers = new();
    private int _requestSequence = 1;
    private int _providerSequence = 1;
    private int _jobSequence = 1;

    public InMemoryPlatformStore()
    {
        SeedProviders();
        SeedRequests();
    }

    public IReadOnlyList<PlatformRequest> Requests => _requests;
    public IReadOnlyList<PlatformProvider> Providers => _providers;

    public string NextRequestId()
    {
        var id = $"REQ-{_requestSequence:0000}";
        _requestSequence += 1;
        return id;
    }

    public string NextProviderId()
    {
        var id = $"PROV-{_providerSequence:0000}";
        _providerSequence += 1;
        return id;
    }

    public string NextJobId()
    {
        var id = $"JOB-{_jobSequence:0000}";
        _jobSequence += 1;
        return id;
    }

    public void AddRequest(PlatformRequest request)
    {
        _requests.Add(request);
    }

    public void AddProvider(PlatformProvider provider)
    {
        _providers.Add(provider);
    }

    public PlatformRequest? FindRequest(string id)
    {
        return _requests.FirstOrDefault(request => request.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public PlatformProvider? FindProvider(string id)
    {
        return _providers.FirstOrDefault(provider => provider.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<PlatformRequest> FindRequestsByCustomer(string customerName)
    {
        return _requests.Where(request => request.CustomerName.Equals(customerName, StringComparison.OrdinalIgnoreCase));
    }

    private void SeedProviders()
    {
        var providers = new[]
        {
            new PlatformProvider
            {
                Id = NextProviderId(),
                Name = "Alpha Plumbing",
                ServiceType = "Plumbing",
                ApprovalStatus = "PENDING",
                Availability = "Offline",
                JobsCompleted = 6,
                Rating = 4.6m,
                Phone = "+216-98-111-222",
                City = "Tunis"
            },
            new PlatformProvider
            {
                Id = NextProviderId(),
                Name = "Bright Electric",
                ServiceType = "Electrical",
                ApprovalStatus = "ACTIVE",
                Availability = "Available",
                JobsCompleted = 18,
                Rating = 4.8m,
                Phone = "+216-98-222-333",
                City = "Ariana"
            },
            new PlatformProvider
            {
                Id = NextProviderId(),
                Name = "CleanWave",
                ServiceType = "Cleaning",
                ApprovalStatus = "ACTIVE",
                Availability = "Busy",
                JobsCompleted = 12,
                Rating = 4.4m,
                Phone = "+216-98-333-444",
                City = "Sfax"
            }
        };

        _providers.AddRange(providers);
    }

    private void SeedRequests()
    {
        var now = DateTime.UtcNow;
        var requests = new[]
        {
            new PlatformRequest
            {
                Id = NextRequestId(),
                ServiceType = "Plumbing",
                Title = "Leaking kitchen pipe",
                Status = RequestStatus.MATCHING,
                Urgency = "Emergency",
                CustomerName = "Nadia Ben Ali",
                CustomerEmail = "nadia@example.com",
                CustomerPhone = "+216-21-555-123",
                Location = "Rue de Marseille",
                City = "Tunis",
                Zip = "1000",
                AssignedProviderId = null,
                CreatedAt = now.AddHours(-6),
                UpdatedAt = now.AddHours(-2),
                Source = "web",
                Notes = "Water on the floor."
            },
            new PlatformRequest
            {
                Id = NextRequestId(),
                ServiceType = "Electrical",
                Title = "Install ceiling fan",
                Status = RequestStatus.ASSIGNED,
                Urgency = "Normal",
                CustomerName = "Ahmed Zaki",
                CustomerEmail = "ahmed@example.com",
                CustomerPhone = "+216-23-444-567",
                Location = "Rue du Lac",
                City = "Ariana",
                Zip = "2040",
                AssignedProviderId = _providers.ElementAtOrDefault(1)?.Id,
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddHours(-5),
                Source = "mobile",
                Notes = "Bring ladder."
            },
            new PlatformRequest
            {
                Id = NextRequestId(),
                ServiceType = "Cleaning",
                Title = "Monthly apartment cleaning",
                Status = RequestStatus.PENDING,
                Urgency = "Normal",
                CustomerName = "Leila Ben",
                CustomerEmail = "leila@example.com",
                CustomerPhone = "+216-29-777-890",
                Location = "Avenue Habib Bourguiba",
                City = "Sfax",
                Zip = "3000",
                AssignedProviderId = null,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-2),
                Source = "web",
                Notes = "2 bedrooms, 1 living room."
            }
        };

        _requests.AddRange(requests);
    }
}

