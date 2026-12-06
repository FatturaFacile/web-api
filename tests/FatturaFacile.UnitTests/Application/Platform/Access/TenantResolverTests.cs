// <copyright file="TenantResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class TenantResolverTests
{
    private static readonly DateTime Origin = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly Guid _userId = Guid.NewGuid();
    private readonly InMemoryRepository<Tenant> _tenants = new();
    private readonly InMemoryRepository<TenantMembership> _memberships = new();
    private readonly Mock<IUserDirectory> _users = new();
    private readonly TenancyOptions _options = new();

    [Fact]
    public Task ResolveAsync_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateResolver().ResolveAsync(null!));

    [Fact]
    public async Task ResolveAsync_ValidContext_ReturnsTenantAndMembership()
    {
        var (tenant, membership) = AddTenant(TenantRoles.Admin);

        var (resolvedTenant, resolvedMembership) = await CreateResolver().ResolveAsync(Request(tenant.Id.ToString()));

        Assert.Same(tenant, resolvedTenant);
        Assert.Same(membership, resolvedMembership);
    }

    [Fact]
    public async Task ResolveAsync_DisabledUser_IsForbidden()
    {
        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateResolver().ResolveAsync(Request(Guid.NewGuid().ToString()) with { UserIsActive = false }));

        Assert.Equal(AccessCodes.AccountDisabled, exception.Code);
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(true, "null")]
    [InlineData(false, null)]
    [InlineData(false, "undefined")]
    public async Task ResolveAsync_MissingHeadersWhenRequired_IsBadRequest(bool omitTenant, string? missingValue)
    {
        var complete = Request(Guid.NewGuid().ToString());
        var request = omitTenant ? complete with { RequestedTenantId = missingValue } : complete with { DeclaredUserId = missingValue };

        var exception = await Assert.ThrowsAsync<BadRequestException>(() => CreateResolver().ResolveAsync(request));

        Assert.Equal(AccessCodes.MissingRequestContext, exception.Code);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000001")]
    public async Task ResolveAsync_DeclaredUserMismatch_IsForbidden(string declared)
    {
        var request = Request(Guid.NewGuid().ToString()) with { DeclaredUserId = declared };

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateResolver().ResolveAsync(request));

        Assert.Equal(AccessCodes.UserMismatch, exception.Code);
    }

    [Fact]
    public async Task ResolveAsync_RequestedTenantNotAGuid_IsNotFound()
    {
        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateResolver().ResolveAsync(Request("acme")));

        Assert.Equal(AccessCodes.TenantNotFound, exception.Code);
        Assert.Equal("acme", exception.Parameters["tenant_id"]);
    }

    [Fact]
    public async Task ResolveAsync_UnknownTenant_IsNotFound()
    {
        var missing = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateResolver().ResolveAsync(Request(missing.ToString())));

        Assert.Equal(AccessCodes.TenantNotFound, exception.Code);
        Assert.Equal(missing, exception.Parameters["tenant_id"]);
    }

    [Fact]
    public async Task ResolveAsync_NotAMember_IsForbidden()
    {
        var tenant = new Tenant("Other", "Other SA");
        _tenants.Items.Add(tenant);
        _memberships.Items.Add(new TenantMembership(tenant.Id, Guid.NewGuid()));

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateResolver().ResolveAsync(Request(tenant.Id.ToString())));

        Assert.Equal(AccessCodes.TenantAccessDenied, exception.Code);
    }

    [Fact]
    public async Task ResolveAsync_SuspendedMembership_IsForbidden()
    {
        var (tenant, membership) = AddTenant(TenantRoles.Admin);
        membership.Suspend(Origin);

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateResolver().ResolveAsync(Request(tenant.Id.ToString())));

        Assert.Equal(AccessCodes.TenantAccessDenied, exception.Code);
    }

    [Fact]
    public async Task ResolveAsync_SuspendedTenant_IsForbidden()
    {
        var (tenant, _) = AddTenant(TenantRoles.Owner);
        tenant.Suspend();

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(() => CreateResolver().ResolveAsync(Request(tenant.Id.ToString())));

        Assert.Equal(AccessCodes.TenantSuspended, exception.Code);
    }

    [Fact]
    public async Task ResolveAsync_MaintenanceOnWrite_IsUnavailableWithConfiguredRetry()
    {
        var (tenant, _) = AddTenant(TenantRoles.Owner);
        tenant.SetMaintenance(enabled: true);
        _options.MaintenanceRetryAfterSeconds = 120;

        var exception = await Assert.ThrowsAsync<ServiceUnavailableException>(
            () => CreateResolver().ResolveAsync(Request(tenant.Id.ToString(), "POST")));

        Assert.Equal(AccessCodes.TenantMaintenance, exception.Code);
        Assert.Equal(120, exception.RetryAfterSeconds);
    }

    [Fact]
    public async Task ResolveAsync_MaintenanceOnRead_IsAllowed()
    {
        var (tenant, _) = AddTenant(TenantRoles.Owner);
        tenant.SetMaintenance(enabled: true);

        var (resolved, _) = await CreateResolver().ResolveAsync(Request(tenant.Id.ToString(), "GET"));

        Assert.Same(tenant, resolved);
    }

    [Fact]
    public async Task ResolveAsync_WritableRoleOnWrite_IsAllowed()
    {
        var (tenant, membership) = AddTenant(TenantRoles.Admin);

        var (_, resolved) = await CreateResolver().ResolveAsync(Request(tenant.Id.ToString(), "POST"));

        Assert.Same(membership, resolved);
    }

    [Fact]
    public async Task ResolveAsync_ReadOnlyRoleOnWrite_IsForbidden()
    {
        var (tenant, _) = AddTenant(TenantRoles.AccountantReadonly);

        var exception = await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => CreateResolver().ResolveAsync(Request(tenant.Id.ToString(), "DELETE")));

        Assert.Equal(AccessCodes.ReadOnlyAccess, exception.Code);
    }

    [Theory]
    [InlineData("GET", false)]
    [InlineData("POST", true)]
    public async Task ResolveAsync_ReadOnlyRoleOnReadOrSafeRoute_IsAllowed(string method, bool safeRoute)
    {
        var (tenant, membership) = AddTenant(TenantRoles.AccountantReadonly);

        var (_, resolved) = await CreateResolver().ResolveAsync(Request(tenant.Id.ToString(), method) with { IsReadOnlySafeRoute = safeRoute });

        Assert.Same(membership, resolved);
    }

    [Fact]
    public async Task ResolveAsync_OptionalContext_FallsBackToPreferredTenant()
    {
        _options.RequireRequestContext = false;
        var (first, _) = AddTenant(TenantRoles.Member, Origin);
        var (preferred, _) = AddTenant(TenantRoles.Member, Origin.AddDays(1));
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(User(preferred.Id));

        var (resolved, _) = await CreateResolver().ResolveAsync(new TenantContextRequest { UserId = _userId, Method = "GET" });

        Assert.Same(preferred, resolved);
        Assert.NotSame(first, resolved);
    }

    [Fact]
    public async Task ResolveAsync_PreferredTenantNotActive_FallsBackToOldestMembership()
    {
        _options.RequireRequestContext = false;
        var (newer, _) = AddTenant(TenantRoles.Member, Origin.AddDays(2));
        var (oldest, _) = AddTenant(TenantRoles.Member, Origin);
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(User(Guid.NewGuid()));

        var (resolved, _) = await CreateResolver().ResolveAsync(new TenantContextRequest { UserId = _userId, Method = "GET", DeclaredUserId = _userId.ToString() });

        Assert.Same(oldest, resolved);
        Assert.NotSame(newer, resolved);
    }

    [Fact]
    public async Task ResolveAsync_UnknownUserWithoutPreference_FallsBackToOldestMembership()
    {
        _options.RequireRequestContext = false;
        var (only, _) = AddTenant(TenantRoles.Member, Origin);
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync((UserInfo?)null);

        var (resolved, _) = await CreateResolver().ResolveAsync(new TenantContextRequest { UserId = _userId, Method = "GET" });

        Assert.Same(only, resolved);
    }

    [Fact]
    public async Task ResolveAsync_UserWithoutPreferredTenant_FallsBackToOldestMembership()
    {
        _options.RequireRequestContext = false;
        var (only, _) = AddTenant(TenantRoles.Member, Origin);
        _users.Setup(u => u.FindAsync(_userId, It.IsAny<CancellationToken>())).ReturnsAsync(User(preferredTenantId: null));

        var (resolved, _) = await CreateResolver().ResolveAsync(new TenantContextRequest { UserId = _userId, Method = "GET" });

        Assert.Same(only, resolved);
    }

    [Fact]
    public async Task ResolveAsync_NoActiveMembership_IsMissingTenantContext()
    {
        _options.RequireRequestContext = false;

        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => CreateResolver().ResolveAsync(new TenantContextRequest { UserId = _userId, Method = "GET" }));

        Assert.Equal(AccessCodes.MissingTenantContext, exception.Code);
    }

    private static UserInfo User(Guid? preferredTenantId) => new()
    {
        Id = Guid.NewGuid(),
        Name = "User",
        Email = "user@example.com",
        Locale = "it-CH",
        PreferredTenantId = preferredTenantId,
    };

    private TenantContextRequest Request(string tenantId, string method = "GET") => new()
    {
        UserId = _userId,
        Method = method,
        RequestedTenantId = tenantId,
        DeclaredUserId = _userId.ToString(),
    };

    private (Tenant Tenant, TenantMembership Membership) AddTenant(string role, DateTime? createdAt = null)
    {
        var tenant = new Tenant("Tenant", "Tenant SA");
        var membership = new TenantMembership(tenant.Id, _userId, role);
        membership.StampCreated(createdAt ?? Origin, by: null);
        _tenants.Items.Add(tenant);
        _memberships.Items.Add(membership);
        return (tenant, membership);
    }

    private TenantResolver CreateResolver() => new(_tenants, _memberships, _users.Object, Options.Create(_options));
}
