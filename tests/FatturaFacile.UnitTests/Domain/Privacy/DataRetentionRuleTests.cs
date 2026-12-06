// <copyright file="DataRetentionRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class DataRetentionRuleTests
{
    [Fact]
    public void Constructor_StartsEnabledWithTheGivenValues()
    {
        var rule = Rule();

        Assert.True(rule.IsEnabled);
        Assert.Equal("note", rule.LegalBasisNote);
        Assert.Equal((730, RetentionExpiryActions.CryptographicAnonymize, false), (rule.RetentionDays, rule.ActionOnExpiry, rule.IsStatutoryLocked));
    }

    [Fact]
    public void Constructor_RefusesInvalidValues()
    {
        Assert.Throws<ArgumentException>(() => new DataRetentionRule(" ", "t", 1, RetentionExpiryActions.HardDelete, false, null));
        Assert.Throws<ArgumentException>(() => new DataRetentionRule("m", " ", 1, RetentionExpiryActions.HardDelete, false, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DataRetentionRule("m", "t", 0, RetentionExpiryActions.HardDelete, false, null));
        Assert.Throws<ArgumentException>(() => new DataRetentionRule("m", "t", 1, "explode", false, null));
    }

    [Fact]
    public void UnlockedRule_AcceptsChanges()
    {
        var rule = Rule();

        rule.ChangeRetentionDays(100);
        rule.ChangeAction(RetentionExpiryActions.HardDelete);
        rule.SetEnabled(enabled: false);
        rule.SetLegalBasisNote(" ");

        Assert.Equal((100, RetentionExpiryActions.HardDelete, false), (rule.RetentionDays, rule.ActionOnExpiry, rule.IsEnabled));
        Assert.Null(rule.LegalBasisNote);
    }

    [Fact]
    public void UnlockedRule_RefusesInvalidChanges()
    {
        var rule = Rule();

        Assert.Throws<ArgumentOutOfRangeException>(() => rule.ChangeRetentionDays(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.ChangeRetentionDays(DataRetentionRule.MaxRetentionDays + 1));
        Assert.Throws<ArgumentException>(() => rule.ChangeAction("explode"));
    }

    [Fact]
    public void LockedRule_FixesThePeriodAndAction_ButAllowsTheFlagAndNote()
    {
        var rule = Rule(locked: true);

        var days = Assert.Throws<BusinessRuleViolationException>(() => rule.ChangeRetentionDays(5));
        Assert.Throws<BusinessRuleViolationException>(() => rule.ChangeAction(RetentionExpiryActions.HardDelete));
        rule.SetEnabled(enabled: false);
        rule.SetLegalBasisNote("kept");

        Assert.Equal("retention_rule_locked", days.Code);
        Assert.False(rule.IsEnabled);
        Assert.Equal("kept", rule.LegalBasisNote);
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var rule = Rule();
        var tenant = Guid.NewGuid();

        rule.AssignTenant(tenant);

        Assert.Equal(tenant, rule.TenantId);
    }

    private static DataRetentionRule Rule(bool locked = false) =>
        new("MOD_034_LEADS", "crm_leads", 730, RetentionExpiryActions.CryptographicAnonymize, locked, " note ");
}
