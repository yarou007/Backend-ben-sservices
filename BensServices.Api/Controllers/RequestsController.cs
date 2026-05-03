using BensServices.Api.Models;
using BensServices.Api.Models.Dtos;
using BensServices.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BensServices.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly InMemoryPlatformStore _store;

    public RequestsController(InMemoryPlatformStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IEnumerable<PlatformRequest>> GetAll()
    {
        return Ok(_store.Requests);
    }

    [HttpGet("{id}")]
    public ActionResult<PlatformRequest> GetById(string id)
    {
        var request = _store.FindRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        return Ok(request);
    }

    [HttpGet("customer/{customerName}")]
    public ActionResult<IEnumerable<PlatformRequest>> GetByCustomer(string customerName)
    {
        var requests = _store.FindRequestsByCustomer(customerName);
        return Ok(requests);
    }

    [HttpPost]
    public ActionResult<PlatformRequest> Create([FromBody] CreateCustomerRequestDto dto)
    {
        var now = DateTime.UtcNow;
        var status = string.Equals(dto.Urgency, "Emergency", StringComparison.OrdinalIgnoreCase)
            ? RequestStatus.MATCHING
            : RequestStatus.PENDING;

        var request = new PlatformRequest
        {
            Id = _store.NextRequestId(),
            ServiceType = dto.ServiceType,
            Title = dto.Title,
            Status = status,
            Urgency = dto.Urgency,
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            Location = dto.Location,
            City = dto.City,
            Zip = dto.Zip,
            AssignedProviderId = null,
            CreatedAt = now,
            UpdatedAt = now,
            Source = dto.Source,
            Notes = dto.Notes
        };

        _store.AddRequest(request);

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    [HttpPatch("{id}/status")]
    public ActionResult<PlatformRequest> UpdateStatus(string id, [FromBody] UpdateRequestStatusDto dto)
    {
        var request = _store.FindRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        request.Status = dto.NextStatus;
        request.UpdatedAt = DateTime.UtcNow;

        if (dto.NextStatus is RequestStatus.CANCELLED or RequestStatus.REJECTED)
        {
            request.AssignedProviderId = null;
        }

        if (dto.NextStatus == RequestStatus.COMPLETED && !string.IsNullOrWhiteSpace(request.AssignedProviderId))
        {
            var provider = _store.FindProvider(request.AssignedProviderId);
            if (provider is not null)
            {
                provider.JobsCompleted += 1;
            }
        }

        return Ok(request);
    }

    [HttpPatch("{id}")]
    public ActionResult<PlatformRequest> UpdateDetails(string id, [FromBody] UpdateRequestDetailsDto dto)
    {
        var request = _store.FindRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        if (dto.Title is not null)
        {
            request.Title = dto.Title;
        }

        if (dto.Location is not null)
        {
            request.Location = dto.Location;
        }

        if (dto.City is not null)
        {
            request.City = dto.City;
        }

        if (dto.Zip is not null)
        {
            request.Zip = dto.Zip;
        }

        if (dto.Notes is not null)
        {
            request.Notes = dto.Notes;
        }

        request.UpdatedAt = DateTime.UtcNow;

        return Ok(request);
    }

    [HttpPost("{id}/assign-provider/{providerId}")]
    public ActionResult<PlatformRequest> AssignProvider(string id, string providerId)
    {
        var request = _store.FindRequest(id);
        if (request is null)
        {
            return NotFound();
        }

        var provider = _store.FindProvider(providerId);
        if (provider is null)
        {
            return NotFound();
        }

        request.AssignedProviderId = provider.Id;
        request.Status = RequestStatus.ASSIGNED;
        request.UpdatedAt = DateTime.UtcNow;

        return Ok(request);
    }
}

