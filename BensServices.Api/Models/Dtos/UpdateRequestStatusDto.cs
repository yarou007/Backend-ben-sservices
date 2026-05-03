using BensServices.Api.Models;

namespace BensServices.Api.Models.Dtos;

public class UpdateRequestStatusDto
{
    public RequestStatus NextStatus { get; set; }
}

