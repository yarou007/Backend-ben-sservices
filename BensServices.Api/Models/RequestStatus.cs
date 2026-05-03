namespace BensServices.Api.Models;

public enum RequestStatus
{
    PENDING,
    MATCHING,
    ASSIGNED,
    ACCEPTED_BY_PROVIDER,
    ON_THE_WAY,
    IN_PROGRESS,
    COMPLETED,
    CANCELLED,
    REJECTED
}

