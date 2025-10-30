using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;

namespace ClientService.Controllers;

[ApiController]
[Route("[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IPublishEndpoint _publisher;

    public ClientsController(IPublishEndpoint publisher)
    {
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClientDto dto)
    {
        var clientId = Guid.NewGuid();

        await _publisher.Publish(new ClientCreated(clientId, dto.Name, dto.Cpf, DateTimeOffset.UtcNow));

        return Accepted(new { clientId });
    }
}

public record CreateClientDto(string Name, string Cpf);
