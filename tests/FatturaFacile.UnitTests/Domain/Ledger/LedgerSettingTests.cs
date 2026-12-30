// <copyright file="LedgerSettingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class LedgerSettingTests
{
    [Fact]
    public void NewSetting_ApprovesNothingAndEnforcesTheImparityPrinciple()
    {
        var setting = new LedgerSetting();

        Assert.False(setting.ManualJournalApprovalRequired);
        Assert.Null(setting.ManualJournalApprovalThreshold);
        Assert.Null(setting.FxUnrealisedGainProvisionAccountId);
        Assert.True(setting.EnforceSwissImparityPrinciple);
        Assert.Null(setting.UnrealisedGainTreatment);
        Assert.Null(setting.TenantId);
    }

    [Fact]
    public void Setters_ChangeThePolicy()
    {
        var setting = new LedgerSetting();
        var account = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        setting.AssignTenant(tenant);
        setting.SetApprovalRequired(required: true);
        setting.SetFxProvisionAccount(account);
        setting.SetEnforceImparity(enforce: false);
        setting.SetGainTreatment(UnrealisedGainTreatments.Suppress);

        Assert.Equal(tenant, setting.TenantId);
        Assert.True(setting.ManualJournalApprovalRequired);
        Assert.Equal(account, setting.FxUnrealisedGainProvisionAccountId);
        Assert.False(setting.EnforceSwissImparityPrinciple);
        Assert.Equal(UnrealisedGainTreatments.Suppress, setting.UnrealisedGainTreatment);
    }

    [Fact]
    public void SetApprovalThreshold_RoundsToFourDecimalsAndAcceptsNull()
    {
        var setting = new LedgerSetting();

        setting.SetApprovalThreshold(12.34565m);
        Assert.Equal(12.3457m, setting.ManualJournalApprovalThreshold);

        setting.SetApprovalThreshold(threshold: null);
        Assert.Null(setting.ManualJournalApprovalThreshold);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100_000_000_000)]
    public void SetApprovalThreshold_RejectsAnOutOfRangeValue(double threshold) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LedgerSetting().SetApprovalThreshold(Math.Round((decimal)threshold, 8, MidpointRounding.ToEven)));

    [Fact]
    public void SetGainTreatment_AcceptsNullAndRejectsAnUnknownTreatment()
    {
        var setting = new LedgerSetting();
        setting.SetGainTreatment(UnrealisedGainTreatments.Provision);

        setting.SetGainTreatment(treatment: null);

        Assert.Null(setting.UnrealisedGainTreatment);
        Assert.Throws<ArgumentException>(() => setting.SetGainTreatment("later"));
    }

    [Fact]
    public void RequiresApprovalFor_IsFalseWhenTheApprovalIsNotRequired() =>
        Assert.False(new LedgerSetting().RequiresApprovalFor(1_000_000m));

    [Fact]
    public void RequiresApprovalFor_WithoutAThresholdApprovesEveryJournal()
    {
        var setting = new LedgerSetting();
        setting.SetApprovalRequired(required: true);

        Assert.True(setting.RequiresApprovalFor(0.01m));
    }

    [Theory]
    [InlineData(999.99, false)]
    [InlineData(1000, true)]
    [InlineData(1000.01, true)]
    public void RequiresApprovalFor_ComparesTheTotalWithTheThreshold(double total, bool expected)
    {
        var setting = new LedgerSetting();
        setting.SetApprovalRequired(required: true);
        setting.SetApprovalThreshold(1000m);

        Assert.Equal(expected, setting.RequiresApprovalFor(Math.Round((decimal)total, 8, MidpointRounding.ToEven)));
    }
}
