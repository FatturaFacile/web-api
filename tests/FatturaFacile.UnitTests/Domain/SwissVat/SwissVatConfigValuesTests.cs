// <copyright file="SwissVatConfigValuesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatConfigValuesTests
{
    [Fact]
    public void Defaults_AreTheValuesOfATenantWithoutAStoredConfiguration()
    {
        var defaults = SwissVatConfigValues.Defaults;

        Assert.Equal(("effective", "agreed", "quarterly", "chf_005", true, 10000m, "CHF"), (defaults.AccountingMethod, defaults.ConsiderationBasis, defaults.ReportingFrequency, defaults.RoundingMode, defaults.AutoDetectBezugsteuer, defaults.BezugsteuerThresholdChf, defaults.DefaultCurrency));
        Assert.Null(defaults.UidMwst);
        Assert.Null(defaults.SssRatePrimary);
        Assert.Null(defaults.Canton);
        Assert.Null(defaults.GlAccountsJson);
    }
}
