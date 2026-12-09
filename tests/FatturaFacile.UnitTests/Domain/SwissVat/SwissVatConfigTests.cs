// <copyright file="SwissVatConfigTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatConfigTests
{
    private static readonly SwissVatConfigValues Defaults = SwissVatConfigValues.Defaults;

    [Fact]
    public void Constructor_KeepsTheSettingsAndRoundTripsThem()
    {
        var values = Defaults with { UidMwst = " CHE-1 ", SssRatePrimary = 6.234m, DefaultCurrency = "eur", Canton = "ZH", GlAccountsJson = /*lang=json,strict*/ "{\"a\":1}", BezugsteuerThresholdChf = 99.999m };

        var config = new SwissVatConfig(values);

        Assert.Equal(("CHE-1", 6.23m, "EUR", "ZH", 100m, /*lang=json,strict*/ "{\"a\":1}"), (config.UidMwst, config.SssRatePrimary, config.DefaultCurrency, config.Canton, config.BezugsteuerThresholdChf, config.GlAccountsJson));
        Assert.Equal(config.ToValues(), new SwissVatConfig(config.ToValues()).ToValues());
        Assert.Null(config.TenantId);
    }

    [Fact]
    public void Revise_ReplacesTheSettingsAndClearsABlankMapping()
    {
        var config = new SwissVatConfig(Defaults with { GlAccountsJson = "[1]" });

        config.Revise(Defaults with { AccountingMethod = "saldosteuersatz", ConsiderationBasis = "received", ReportingFrequency = "monthly", RoundingMode = "standard_001", AutoDetectBezugsteuer = false, GlAccountsJson = " " });

        Assert.Equal(("saldosteuersatz", "received", "monthly", "standard_001", false, null), (config.AccountingMethod, config.ConsiderationBasis, config.ReportingFrequency, config.RoundingMode, config.AutoDetectBezugsteuer, config.GlAccountsJson));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var config = new SwissVatConfig(Defaults);

        config.AssignTenant(tenant);

        Assert.Equal(tenant, config.TenantId);
    }

    [Theory]
    [InlineData("accounting")]
    [InlineData("consideration")]
    [InlineData("frequency")]
    [InlineData("rounding")]
    [InlineData("rateLow")]
    [InlineData("rateHigh")]
    [InlineData("secondaryHigh")]
    [InlineData("threshold")]
    [InlineData("currency")]
    public void Constructor_RejectsInvalidSettings(string which)
    {
        var values = which switch
        {
            "accounting" => Defaults with { AccountingMethod = "x" },
            "consideration" => Defaults with { ConsiderationBasis = "x" },
            "frequency" => Defaults with { ReportingFrequency = "x" },
            "rounding" => Defaults with { RoundingMode = "x" },
            "rateLow" => Defaults with { SssRatePrimary = 0.09m },
            "rateHigh" => Defaults with { SssRatePrimary = 10.01m },
            "secondaryHigh" => Defaults with { SssRateSecondary = 11m },
            "threshold" => Defaults with { BezugsteuerThresholdChf = -1m },
            _ => Defaults with { DefaultCurrency = "EU" },
        };

        _ = Assert.Throws<ArgumentException>(() => new SwissVatConfig(values));
    }

    [Fact]
    public void Constructor_AcceptsTheBoundaryRates()
    {
        var config = new SwissVatConfig(Defaults with { SssRatePrimary = 0.1m, SssRateSecondary = 10m });

        Assert.Equal((0.1m, 10m), (config.SssRatePrimary, config.SssRateSecondary));
    }

    [Fact]
    public void Revise_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => new SwissVatConfig(Defaults).Revise(null!));

    [Fact]
    public void Constructor_RejectsTooLongTexts() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SwissVatConfig(Defaults with { UidMwst = new string('u', 33) }));
}
