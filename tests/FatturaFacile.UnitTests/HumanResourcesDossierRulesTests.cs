// <copyright file="HumanResourcesDossierRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests;

/// <summary>Identifier check digits, cross-border regime, remote work thresholds and dossier access levels.</summary>
public sealed class HumanResourcesDossierRulesTests
{
    /// <summary>AHV numbers are checked on prefix, length and check digit.</summary>
    /// <param name="value">The number.</param>
    /// <param name="expected">The outcome.</param>
    [Theory]
    [InlineData("756.9217.0769.85", true)]
    [InlineData("756.9217.0769.84", false)]
    [InlineData("755.9217.0769.85", false)]
    [InlineData("756", false)]
    public void SwissAhv_IsChecked(string value, bool expected) => Assert.Equal(expected, FiscalIdentifiers.IsSwissAhv(value));

    /// <summary>Italian tax codes are checked on format and control letter.</summary>
    /// <param name="value">The code.</param>
    /// <param name="expected">The outcome.</param>
    [Theory]
    [InlineData("RSSMRA85T10A562S", true)]
    [InlineData("rssmra85t10a562s", true)]
    [InlineData("RSSMRA85T10A562A", false)]
    [InlineData("RSSMRA", false)]
    public void ItalianTaxCode_IsChecked(string value, bool expected) => Assert.Equal(expected, FiscalIdentifiers.IsItalianTaxCode(value));

    /// <summary>IBANs are checked with the modulo 97 rule.</summary>
    /// <param name="value">The IBAN.</param>
    /// <param name="expected">The outcome.</param>
    [Theory]
    [InlineData("CH93 0076 2011 6238 5295 7", true)]
    [InlineData("IT60X0542811101000000123456", true)]
    [InlineData("CH93 0076 2011 6238 5295 8", false)]
    [InlineData("XX", false)]
    public void Iban_IsChecked(string value, bool expected) => Assert.Equal(expected, FiscalIdentifiers.IsIban(value));

    /// <summary>The regime depends on the border zone and on the date of the 2023 agreement.</summary>
    [Fact]
    public void Regime_DependsOnZoneAndDate()
    {
        Assert.Equal(CrossBorderRegimes.Old, CrossBorderRules.Regime(new DateOnly(2023, 7, 16), withinBorderZone: true));
        Assert.Equal(CrossBorderRegimes.New, CrossBorderRules.Regime(new DateOnly(2023, 7, 17), withinBorderZone: true));
        Assert.Equal(CrossBorderRegimes.NotApplicable, CrossBorderRules.Regime(new DateOnly(2024, 1, 1), withinBorderZone: false));
        Assert.Equal(CrossBorderRegimes.NotApplicable, CrossBorderRules.Regime(firstEmployment: null, withinBorderZone: true));
    }

    /// <summary>Remote work is graded against the cap, with a warning from 20 percent.</summary>
    /// <param name="used">The days used.</param>
    /// <param name="expected">The level.</param>
    [Theory]
    [InlineData(10, "ok")]
    [InlineData(20, "warning")]
    [InlineData(25, "critical")]
    public void Telework_IsGraded(int used, string expected) =>
        Assert.Equal(expected, TeleworkRules.AlertLevel(new WorkPermitProfile { AnnualWorkingDaysBaseline = 100, RemoteWorkDaysUsedYtd = used }));

    /// <summary>Sensitive access wins over self, self over team.</summary>
    [Fact]
    public void AccessLevel_IsResolved()
    {
        var user = Guid.NewGuid();
        var own = new Employee { UserId = user };
        var other = new Employee();

        Assert.Equal(DossierAccessLevels.Sensitive, new DossierViewer(user, Sensitive: true, Team: false).LevelFor(own));
        Assert.Equal(DossierAccessLevels.Self, new DossierViewer(user, Sensitive: false, Team: true).LevelFor(own));
        Assert.Equal(DossierAccessLevels.Team, new DossierViewer(user, Sensitive: false, Team: true).LevelFor(other));
        Assert.Equal(DossierAccessLevels.None, new DossierViewer(UserId: null, Sensitive: false, Team: false).LevelFor(other));
        Assert.True(DossierViewerExtensions.ShowsPersonalData(DossierAccessLevels.Self));
        Assert.False(DossierViewerExtensions.ShowsPersonalData(DossierAccessLevels.Team));
    }
}
