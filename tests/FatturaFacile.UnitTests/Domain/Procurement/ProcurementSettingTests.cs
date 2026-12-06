// <copyright file="ProcurementSettingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class ProcurementSettingTests
{
    [Fact]
    public void New_HasTheLaravelDefaults()
    {
        var settings = new ProcurementSetting();

        Assert.Equal((0m, 0m, 0m, 0m, true, "2015", "warning"), (settings.OverReceiptTolerancePercent, settings.UnderReceiptTolerancePercent, settings.PriceTolerancePercent, settings.PriceToleranceAmount, settings.BlockInvoiceOnMismatch, settings.LandedCostClearingAccountCode, settings.BudgetEnforcementPolicy));
        Assert.Equal((false, false, true, 0, 2, 5, 15), (settings.AutoGeneratePurchaseSuggestions, settings.AutoConvertSuggestionsToDraftPo, settings.UseForecastDemand, settings.ForecastExtraCoverDays, settings.NcrPenaltyMinor, settings.NcrPenaltyMajor, settings.NcrPenaltyCritical));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var settings = new ProcurementSetting();
        var tenant = Guid.NewGuid();

        settings.AssignTenant(tenant);

        Assert.Equal(tenant, settings.TenantId);
    }

    [Fact]
    public void Apply_ChangesOnlyTheMembersThatAreSet()
    {
        var settings = new ProcurementSetting();

        settings.Apply(new ProcurementSettingsChange { OverReceiptTolerancePercent = 5.126m, PriceToleranceAmount = 10m, BlockInvoiceOnMismatch = false, NcrPenaltyMajor = 9 });

        Assert.Equal((5.13m, 0m, 10m, false, 2, 9, 15), (settings.OverReceiptTolerancePercent, settings.UnderReceiptTolerancePercent, settings.PriceToleranceAmount, settings.BlockInvoiceOnMismatch, settings.NcrPenaltyMinor, settings.NcrPenaltyMajor, settings.NcrPenaltyCritical));
    }

    [Fact]
    public void Apply_ChangesEveryMember()
    {
        var settings = new ProcurementSetting();

        settings.Apply(new ProcurementSettingsChange
        {
            OverReceiptTolerancePercent = 1m,
            UnderReceiptTolerancePercent = 2m,
            PriceTolerancePercent = 3m,
            PriceToleranceAmount = 4m,
            BlockInvoiceOnMismatch = false,
            LandedCostClearingAccountCode = " 2099 ",
            BudgetEnforcementPolicy = "hard_block",
            AutoGeneratePurchaseSuggestions = true,
            AutoConvertSuggestionsToDraftPo = true,
            UseForecastDemand = false,
            ForecastExtraCoverDays = 30,
            NcrPenaltyMinor = 1,
            NcrPenaltyMajor = 2,
            NcrPenaltyCritical = 3,
        });

        Assert.Equal((1m, 2m, 3m, 4m, false, "2099", "hard_block"), (settings.OverReceiptTolerancePercent, settings.UnderReceiptTolerancePercent, settings.PriceTolerancePercent, settings.PriceToleranceAmount, settings.BlockInvoiceOnMismatch, settings.LandedCostClearingAccountCode, settings.BudgetEnforcementPolicy));
        Assert.Equal((true, true, false, 30, 1, 2, 3), (settings.AutoGeneratePurchaseSuggestions, settings.AutoConvertSuggestionsToDraftPo, settings.UseForecastDemand, settings.ForecastExtraCoverDays, settings.NcrPenaltyMinor, settings.NcrPenaltyMajor, settings.NcrPenaltyCritical));
    }

    [Fact]
    public void Apply_RejectsOutOfRangeValues()
    {
        var settings = new ProcurementSetting();

        Assert.Throws<ArgumentNullException>(() => settings.Apply(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { PriceTolerancePercent = 100.01m }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { PriceTolerancePercent = -1m }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { PriceToleranceAmount = -0.01m }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { ForecastExtraCoverDays = 366 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { NcrPenaltyMinor = -1 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { BudgetEnforcementPolicy = "block" }));
        Assert.Throws<ArgumentException>(() => settings.Apply(new ProcurementSettingsChange { LandedCostClearingAccountCode = " " }));
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Apply(new ProcurementSettingsChange { LandedCostClearingAccountCode = new string('9', 21) }));
    }

    [Theory]
    [InlineData("warning", true)]
    [InlineData("hard_block", true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void IsValidPolicy_KnowsTheTwoPolicies(string? policy, bool expected) =>
        Assert.Equal(expected, ProcurementSetting.IsValidPolicy(policy));
}
