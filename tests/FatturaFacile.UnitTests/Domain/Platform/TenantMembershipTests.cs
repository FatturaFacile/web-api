// <copyright file="TenantMembershipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantMembershipTests
{
    [Fact]
    public void Constructor_DefaultsToMemberRole()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();

        var membership = new TenantMembership(tenant, user);

        Assert.Equal(tenant, membership.TenantId);
        Assert.Equal(user, membership.UserId);
        Assert.Equal(TenantRoles.Member, membership.Role);
        Assert.Empty(membership.Permissions);
        Assert.False(membership.IsSuspended);
        Assert.False(membership.IsOwner);
    }

    [Fact]
    public void Constructor_OwnerRole_IsOwner() =>
        Assert.True(new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), " owner ").IsOwner);

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Equal("tenantId", Assert.Throws<ArgumentException>(() => new TenantMembership(Guid.Empty, Guid.NewGuid())).ParamName);
        Assert.Equal("userId", Assert.Throws<ArgumentException>(() => new TenantMembership(Guid.NewGuid(), Guid.Empty)).ParamName);
        Assert.Throws<ArgumentException>(() => new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), " "));
    }

    [Fact]
    public void ChangeRole_TrimsRole()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid());

        membership.ChangeRole(" admin ");

        Assert.Equal(TenantRoles.Admin, membership.Role);
        Assert.Throws<ArgumentException>(() => membership.ChangeRole(string.Empty));
    }

    [Fact]
    public void Grant_AddsTrimmedTokenOnce()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid());

        membership.Grant(" sales.read ");
        membership.Grant("sales.read");

        Assert.Equal(["sales.read"], membership.Permissions);
        Assert.Throws<ArgumentException>(() => membership.Grant(" "));
    }

    [Fact]
    public void Revoke_RemovesToken()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid());
        membership.Grant("a");
        membership.Grant("b");

        membership.Revoke(" a ");
        membership.Revoke("missing");

        Assert.Equal(["b"], membership.Permissions);
        Assert.Throws<ArgumentException>(() => membership.Revoke(" "));
    }

    [Fact]
    public void ReplacePermissions_ReplacesAll()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid());
        membership.Grant("old");

        membership.ReplacePermissions(["x", " x ", "y"]);

        Assert.Equal(["x", "y"], membership.Permissions);
        Assert.Throws<ArgumentNullException>(() => membership.ReplacePermissions(null!));
    }

    [Fact]
    public void Suspend_And_Reactivate_ToggleState()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid());
        var at = new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Utc);

        membership.Suspend(at);

        Assert.True(membership.IsSuspended);
        Assert.Equal(at, membership.SuspendedAt);

        membership.Reactivate();

        Assert.False(membership.IsSuspended);
    }
}
