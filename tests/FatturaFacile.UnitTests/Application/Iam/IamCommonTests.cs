// <copyright file="IamCommonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Iam;

public sealed class IamCommonTests
{
    [Fact]
    public void OpaqueToken_GeneratesUniqueHexAndHashesDeterministically()
    {
        var first = OpaqueToken.Generate();
        var second = OpaqueToken.Generate();

        Assert.Equal(OpaqueToken.Length, first.Length);
        Assert.NotEqual(first, second);
        Assert.Matches("^[0-9a-f]+$", first);
        Assert.Equal(OpaqueToken.Hash(first), OpaqueToken.Hash(first));
        Assert.NotEqual(first, OpaqueToken.Hash(first));
        Assert.Equal(64, OpaqueToken.Hash("x").Length);
        _ = Assert.Throws<ArgumentNullException>(() => OpaqueToken.Hash(null!));
    }

    [Fact]
    public void PasswordSetResult_ExposesSuccessAndFailure()
    {
        var failure = PasswordSetResult.Failure(["a", "b"]);

        Assert.True(PasswordSetResult.Success.Succeeded);
        Assert.Empty(PasswordSetResult.Success.Errors);
        Assert.False(failure.Succeeded);
        Assert.Equal(["a", "b"], failure.Errors);
        _ = Assert.Throws<ArgumentNullException>(() => PasswordSetResult.Failure(null!));
    }

    [Fact]
    public async Task PasswordConfirmationGuard_ReturnsTheUserWhenThePasswordMatches()
    {
        var userId = Guid.NewGuid();
        var user = new Mock<ICurrentUserService>();
        var accounts = new Mock<IAccountGateway>();
        user.SetupGet(u => u.UserId).Returns(userId);
        _ = accounts.Setup(a => a.CheckPasswordAsync(userId, "right", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var guard = new PasswordConfirmationGuard(user.Object, accounts.Object);

        var confirmed = await guard.RequireAsync("right", CancellationToken.None);
        var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => guard.RequireAsync("wrong", CancellationToken.None));
        var empty = await Assert.ThrowsAsync<RequestValidationException>(() => guard.RequireAsync(string.Empty, CancellationToken.None));
        var missing = await Assert.ThrowsAsync<RequestValidationException>(() => guard.RequireAsync(null, CancellationToken.None));

        Assert.Equal(userId, confirmed);
        Assert.Contains("current_password", wrong.Errors.Keys);
        Assert.Contains("current_password", empty.Errors.Keys);
        Assert.Contains("current_password", missing.Errors.Keys);
        user.SetupGet(u => u.UserId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => guard.RequireAsync("right", CancellationToken.None));
    }

    [Fact]
    public async Task SecurityPolicyProvider_ReturnsTheStoredPolicyOrTheDefaults()
    {
        var tenant = Guid.NewGuid();
        var stored = new TenantSecurityPolicy();
        stored.AssignTenant(tenant);
        stored.Apply(SecurityPolicyValues.Default with { PasswordMinLength = 20 });
        var repository = new InMemoryRepository<TenantSecurityPolicy>(stored);
        var provider = new SecurityPolicyProvider(new InMemoryCrossTenantReader<TenantSecurityPolicy>(repository));

        var own = await provider.ForTenantAsync(tenant, CancellationToken.None);
        var other = await provider.ForTenantAsync(Guid.NewGuid(), CancellationToken.None);
        var none = await provider.ForTenantAsync(null, CancellationToken.None);

        Assert.Equal(20, own.PasswordMinLength);
        Assert.Same(SecurityPolicyValues.Default, other);
        Assert.Same(SecurityPolicyValues.Default, none);
    }

    [Fact]
    public void AddIam_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddIam();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(ISecurityAuditWriter) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(IUserSessionRegistry));
        Assert.Contains(services, d => d.ServiceType == typeof(ISecurityPolicyProvider));
        _ = Assert.Throws<ArgumentNullException>(() => IamRegistration.AddIam(null!));
    }
}
