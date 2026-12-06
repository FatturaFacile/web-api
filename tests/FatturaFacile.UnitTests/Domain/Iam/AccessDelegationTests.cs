// <copyright file="AccessDelegationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.UnitTests.Domain.Iam;

public sealed class AccessDelegationTests
{
    private static readonly DateTime Start = new(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime End = Start.AddDays(7);

    [Fact]
    public void Constructor_RejectsSelfDelegation()
    {
        var user = Guid.NewGuid();

        var error = Assert.Throws<BusinessRuleViolationException>(() => new AccessDelegation(user, user, "admin", Start, End));

        Assert.Equal(AccessDelegation.SelfDelegationCode, error.Code);
    }

    [Fact]
    public void Constructor_RejectsAnEmptyOrReversedPeriod()
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => new AccessDelegation(Guid.NewGuid(), Guid.NewGuid(), "admin", Start, Start));

        Assert.Equal(AccessDelegation.InvalidPeriodCode, error.Code);
    }

    [Fact]
    public void Constructor_RejectsABlankRole() =>
        Assert.Throws<ArgumentException>(() => new AccessDelegation(Guid.NewGuid(), Guid.NewGuid(), " ", Start, End));

    [Fact]
    public void LimitTo_NormalizesDeduplicatesAndSkipsBlanks()
    {
        var delegation = New();

        delegation.LimitTo([" Sales ", "sales", string.Empty, "crm"]);

        Assert.Equal(["sales", "crm"], delegation.Modules);
        Assert.True(delegation.Covers("crm"));
        Assert.False(delegation.Covers("system"));
    }

    [Fact]
    public void Covers_EveryModuleWhenNoneIsListed() => Assert.True(New().Covers("anything"));

    [Fact]
    public void Justify_TrimsAndClearsTheReason()
    {
        var delegation = New();

        delegation.Justify("  holiday ");
        Assert.Equal("holiday", delegation.Reason);

        delegation.Justify(" ");
        Assert.Null(delegation.Reason);
    }

    [Fact]
    public void StatusAt_CoversEveryPhase()
    {
        var delegation = New();

        Assert.Equal("scheduled", delegation.StatusAt(Start.AddMinutes(-1)));
        Assert.Equal("active", delegation.StatusAt(Start));
        Assert.Equal("expired", delegation.StatusAt(End));
        Assert.True(delegation.IsActiveAt(Start.AddDays(1)));
        Assert.False(delegation.IsActiveAt(End));

        delegation.Revoke(Start.AddDays(2));
        Assert.Equal("revoked", delegation.StatusAt(Start.AddDays(1)));
        Assert.False(delegation.IsActiveAt(Start.AddDays(1)));
    }

    [Fact]
    public void Revoke_KeepsTheFirstRevocationInstant()
    {
        var delegation = New();

        delegation.Revoke(Start.AddDays(1));
        delegation.Revoke(Start.AddDays(3));

        Assert.Equal(Start.AddDays(1), delegation.RevokedAt);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var delegation = New();
        var tenant = Guid.NewGuid();

        delegation.AssignTenant(tenant);

        Assert.Equal(tenant, delegation.TenantId);
    }

    private static AccessDelegation New() => new(Guid.NewGuid(), Guid.NewGuid(), " admin ", Start, End);
}
