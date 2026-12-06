// <copyright file="TenantInvitationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class TenantInvitationTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_NormalizesAndStartsPending()
    {
        var invitation = new TenantInvitation(" Jane@Example.TEST ", " member ", "hash", Now.AddDays(7));

        Assert.Equal("jane@example.test", invitation.Email);
        Assert.Equal("member", invitation.Role);
        Assert.Equal("hash", invitation.TokenHash);
        Assert.Equal(TenantInvitation.Pending, invitation.Status);
        Assert.True(invitation.CanBeAccepted(Now));
    }

    [Fact]
    public void Constructor_RejectsBlankArguments()
    {
        _ = Assert.Throws<ArgumentException>(() => new TenantInvitation(" ", "member", "hash", null));
        _ = Assert.Throws<ArgumentException>(() => new TenantInvitation("a@b.test", string.Empty, "hash", null));
        _ = Assert.Throws<ArgumentException>(() => new TenantInvitation("a@b.test", "member", " ", null));
    }

    [Fact]
    public void Describe_StoresTheInviterAndDistinctModules()
    {
        var invitation = new TenantInvitation("a@b.test", "member", "hash", null);
        var inviter = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        invitation.Describe(inviter, [" crm ", "crm", " ", "sales"]);
        invitation.AssignTenant(tenant);
        invitation.MarkSent(Now);

        Assert.Equal(inviter, invitation.InvitedBy);
        Assert.Equal(["crm", "sales"], invitation.Modules);
        Assert.Equal(tenant, invitation.TenantId);
        Assert.Equal(Now, invitation.LastSentAt);
        _ = Assert.Throws<ArgumentNullException>(() => invitation.Describe(null, null!));
    }

    [Fact]
    public void CanBeAccepted_DependsOnStatusAndExpiry()
    {
        var open = new TenantInvitation("a@b.test", "member", "hash", null);
        var expired = new TenantInvitation("a@b.test", "member", "hash", Now);
        var accepted = new TenantInvitation("a@b.test", "member", "hash", null);
        var revoked = new TenantInvitation("a@b.test", "member", "hash", null);

        accepted.Accept(Now);
        revoked.Revoke(Now);

        Assert.True(open.CanBeAccepted(Now));
        Assert.False(expired.CanBeAccepted(Now));
        Assert.False(accepted.CanBeAccepted(Now));
        Assert.False(revoked.CanBeAccepted(Now));
        Assert.Equal(TenantInvitation.Accepted, accepted.Status);
        Assert.Equal(Now, accepted.AcceptedAt);
        Assert.Equal(TenantInvitation.Revoked, revoked.Status);
        Assert.Equal(Now, revoked.RevokedAt);
    }
}
