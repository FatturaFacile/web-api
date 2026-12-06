// <copyright file="SecurityAuditEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class SecurityAuditEntryTests
{
    private static readonly DateTime Now = new(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_TrimsAndStartsAtGenesis()
    {
        var entry = new SecurityAuditEntry(" auth.login ", " success ", Now);

        Assert.Equal("auth.login", entry.EventType);
        Assert.Equal("success", entry.Status);
        Assert.Equal(Now, entry.OccurredAt);
        Assert.Equal(SecurityAuditEntry.GenesisHash, entry.PreviousHash);
        Assert.Equal(SecurityAuditEntry.GenesisHash, entry.CurrentHash);
        _ = Assert.Throws<ArgumentException>(() => new SecurityAuditEntry(" ", "success", Now));
        _ = Assert.Throws<ArgumentException>(() => new SecurityAuditEntry("x", string.Empty, Now));
    }

    [Fact]
    public void Describe_NormalizesBlankValues()
    {
        var subject = Guid.NewGuid();
        var actor = Guid.NewGuid();
        var entry = new SecurityAuditEntry("e", "success", Now);

        entry.Describe(subject, actor, " password ", " totp ", " why ", " 10.0.0.1 ", " agent ");
        Assert.Equal(subject, entry.SubjectUserId);
        Assert.Equal(actor, entry.ActorUserId);
        Assert.Equal("password", entry.AuthMethod);
        Assert.Equal("totp", entry.MfaMethod);
        Assert.Equal("why", entry.Reason);
        Assert.Equal("10.0.0.1", entry.IpAddress);
        Assert.Equal("agent", entry.UserAgent);

        entry.Describe(null, null, " ", string.Empty, null, " ", null);
        Assert.Null(entry.AuthMethod);
        Assert.Null(entry.MfaMethod);
        Assert.Null(entry.Reason);
        Assert.Null(entry.IpAddress);
        Assert.Null(entry.UserAgent);
    }

    [Fact]
    public void Chain_ComputesAVerifiableHashThatDetectsTampering()
    {
        var tenant = Guid.NewGuid();
        var first = new SecurityAuditEntry("e", "success", Now);
        first.AssignTenant(tenant);
        first.Describe(Guid.NewGuid(), Guid.NewGuid(), "password", "totp", "r", null, null);
        first.Chain(1, SecurityAuditEntry.GenesisHash);
        var second = new SecurityAuditEntry("e2", "failure", Now.AddSeconds(1));
        second.Chain(2, first.CurrentHash);

        Assert.Equal(tenant, first.TenantId);
        Assert.Equal(1, first.Sequence);
        Assert.NotEqual(SecurityAuditEntry.GenesisHash, first.CurrentHash);
        Assert.True(first.VerifyHash());
        Assert.True(second.VerifyHash());
        Assert.Equal(first.CurrentHash, second.PreviousHash);

        first.Describe(null, null, null, null, "tampered", null, null);
        Assert.False(first.VerifyHash());
    }

    [Fact]
    public void Chain_RejectsABlankPreviousHash()
    {
        var entry = new SecurityAuditEntry("e", "success", Now);

        _ = Assert.Throws<ArgumentException>(() => entry.Chain(1, " "));
    }
}
