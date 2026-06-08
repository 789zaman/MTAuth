using MediatR;
using Microsoft.AspNetCore.Mvc;
using MTAuth.Api.Contracts;
using MTAuth.Application.Tenants.CreateTenant;

namespace MTAuth.Api.Controllers;

[Route("api/v1/tenants")]
public sealed class TenantsController : ApiControllerBase
{
    private readonly ISender _sender;

    public TenantsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateTenantCommand(request.Name, request.Slug), cancellationToken);
        return FromResult(result, tenantId => CreatedAtAction(nameof(Create), new { id = tenantId }, new { tenantId }));
    }
}
