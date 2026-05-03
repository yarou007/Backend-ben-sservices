using BensServices.Api.Models;
using BensServices.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BensServices.Api.Controllers;

[ApiController]
[Route("api/providers")]
public class ProvidersController : ControllerBase
{
    private readonly InMemoryPlatformStore _store;

    public ProvidersController(InMemoryPlatformStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IEnumerable<PlatformProvider>> GetAll()
    {
        return Ok(_store.Providers);
    }

    [HttpPost("{id}/approve")]
    public ActionResult<PlatformProvider> Approve(string id)
    {
        var provider = _store.FindProvider(id);
        if (provider is null)
        {
            return NotFound();
        }

        provider.ApprovalStatus = "ACTIVE";
        provider.Availability = "Available";

        return Ok(provider);
    }

    [HttpPost("{id}/reject")]
    public ActionResult<PlatformProvider> Reject(string id)
    {
        var provider = _store.FindProvider(id);
        if (provider is null)
        {
            return NotFound();
        }

        provider.ApprovalStatus = "REJECTED";
        provider.Availability = "Offline";

        return Ok(provider);
    }

    [HttpGet("{id}/jobs")]
    public ActionResult<IEnumerable<JobRecord>> GetJobs(string id)
    {
        var provider = _store.FindProvider(id);
        if (provider is null)
        {
            return NotFound();
        }

        var jobs = _store.Requests
            .Where(request =>
                string.Equals(request.AssignedProviderId, provider.Id, StringComparison.OrdinalIgnoreCase) ||
                (request.AssignedProviderId is null &&
                 (request.Status == RequestStatus.PENDING || request.Status == RequestStatus.MATCHING)))
            .Select(request => new JobRecord
            {
                Id = _store.NextJobId(),
                RequestId = request.Id,
                ServiceType = request.ServiceType,
                Title = request.Title,
                Status = request.Status,
                Urgency = request.Urgency,
                Location = request.Location,
                City = request.City,
                CustomerName = request.CustomerName,
                AssignedProviderId = request.AssignedProviderId,
                CreatedAt = request.CreatedAt
            })
            .ToList();

        return Ok(jobs);
    }

    [HttpPost("{id}/accept-job/{requestId}")]
    public ActionResult<PlatformRequest> AcceptJob(string id, string requestId)
    {
        var provider = _store.FindProvider(id);
        if (provider is null)
        {
            return NotFound();
        }

        var request = _store.FindRequest(requestId);
        if (request is null)
        {
            return NotFound();
        }

        request.AssignedProviderId = provider.Id;
        request.Status = RequestStatus.ACCEPTED_BY_PROVIDER;
        request.UpdatedAt = DateTime.UtcNow;

        return Ok(request);
    }

    [HttpPost("{id}/decline-job/{requestId}")]
    public ActionResult<PlatformRequest> DeclineJob(string id, string requestId)
    {
        var provider = _store.FindProvider(id);
        if (provider is null)
        {
            return NotFound();
        }

        var request = _store.FindRequest(requestId);
        if (request is null)
        {
            return NotFound();
        }

        if (!string.Equals(request.AssignedProviderId, provider.Id, StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Request is not assigned to this provider.");
        }

        request.AssignedProviderId = null;
        request.Status = RequestStatus.MATCHING;
        request.UpdatedAt = DateTime.UtcNow;

        return Ok(request);
    }
}

