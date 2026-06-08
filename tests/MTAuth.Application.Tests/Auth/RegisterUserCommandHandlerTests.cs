using FluentAssertions;
using MTAuth.Application.Auth.Register;

namespace MTAuth.Application.Tests.Auth;

public sealed class RegisterUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_registers_user_issues_tokens_and_sends_verification_email()
    {
        var tenants = new FakeTenantRepository();
        var tenant = MTAuth.Domain.Tenants.Tenant.Create("Acme", "acme").Value!;
        await tenants.AddAsync(tenant, CancellationToken.None);

        var users = new FakeUserRepository();
        var unitOfWork = new FakeUnitOfWork();
        var email = new FakeEmailService();
        var handler = new RegisterUserCommandHandler(users, tenants, new FakePasswordHasher(), new FakeTokenService(), new FakeClock(), unitOfWork, email);

        var result = await handler.Handle(new RegisterUserCommand(tenant.Id, "USER@example.com", "SuperSecretPassword!", "User One"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.RefreshToken.Should().StartWith("refresh:");
        users.Users.Should().ContainSingle(x => x.Email == "user@example.com");
        email.VerificationEmails.Should().Be(1);
        unitOfWork.SaveCount.Should().Be(1);
    }
}
