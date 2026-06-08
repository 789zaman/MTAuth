using FluentAssertions;
using MTAuth.Application.Tenants.CreateTenant;

namespace MTAuth.Application.Tests.Tenants;

public sealed class CreateTenantCommandHandlerTests
{
    [Fact]
    public async Task Handle_creates_tenant_when_slug_is_available()
    {
        var tenants = new FakeTenantRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateTenantCommandHandler(tenants, unitOfWork);

        var result = await handler.Handle(new CreateTenantCommand("Acme", "acme"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        tenants.Tenants.Should().ContainSingle();
        unitOfWork.SaveCount.Should().Be(1);
    }

    [Fact]
    public async Task Handle_returns_failure_when_slug_exists()
    {
        var tenants = new FakeTenantRepository();
        var unitOfWork = new FakeUnitOfWork();
        var existing = MTAuth.Domain.Tenants.Tenant.Create("Acme", "acme").Value!;
        await tenants.AddAsync(existing, CancellationToken.None);
        var handler = new CreateTenantCommandHandler(tenants, unitOfWork);

        var result = await handler.Handle(new CreateTenantCommand("Acme 2", "acme"), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("Tenant.SlugAlreadyExists");
        unitOfWork.SaveCount.Should().Be(0);
    }
}
