// <copyright file="PosTerminalSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.UnitTests.PointOfSale;

/// <summary>The effective settings of a till and the life cycle of a shift.</summary>
public sealed class PosTerminalSettingsTests
{
    /// <summary>A till without stored settings gets the defaults of its jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="rounding">The expected rounding mode.</param>
    /// <param name="largest">The expected largest denomination.</param>
    [Theory]
    [InlineData("IT", "none", "500.00")]
    [InlineData("CH", "chf_005", "1000.00")]
    public void Of_WithoutStoredSettings_UsesTheJurisdictionDefaults(string jurisdiction, string rounding, string largest)
    {
        var settings = PosTerminalSettings.Of(new PosTerminal { Jurisdiction = jurisdiction });

        Assert.Equal(rounding, settings.Rounding.Mode);
        Assert.Equal(largest, settings.CashDenominations[0]);
        Assert.Equal("0.0100", settings.LoyaltyPointValue);
        Assert.Equal("F8", settings.Shortcuts["park"]);
    }

    /// <summary>Stored values replace the defaults and keep the untouched shortcuts.</summary>
    [Fact]
    public void Of_WithStoredSettings_OverridesTheDefaults()
    {
        var input = new PosTerminalSettingsInput(
            Shortcuts: new Dictionary<string, string>(StringComparer.Ordinal) { ["park"] = "F6" },
            Rounding: new PosRoundingInput("none"),
            LoyaltyPointValue: 0.5m,
            CashDenominations: [10m]);

        var settings = PosTerminalSettings.Of(new PosTerminal { Jurisdiction = "CH", SettingsJson = PosTerminalSettings.Serialize(input) });

        Assert.Equal("F6", settings.Shortcuts["park"]);
        Assert.Equal("F2", settings.Shortcuts["search"]);
        Assert.Equal("none", settings.Rounding.Mode);
        Assert.Equal("0.5000", settings.LoyaltyPointValue);
        Assert.Equal(["10.00"], settings.CashDenominations);
    }

    /// <summary>Open and closing control hold the till; only closed shifts show their totals.</summary>
    /// <param name="status">The status.</param>
    /// <param name="holds">Whether it holds the till.</param>
    /// <param name="final">Whether the totals are visible.</param>
    [Theory]
    [InlineData("open", true, false)]
    [InlineData("closing_control", true, false)]
    [InlineData("closed", false, true)]
    [InlineData("posted_to_gl", false, true)]
    public void SessionStatus_DrivesTheTillAndTheBlindCount(string status, bool holds, bool final)
    {
        Assert.Equal(holds, PosSessionStatuses.HoldsTerminal(status));
        Assert.Equal(final, PosSessionStatuses.IsFinal(status));
    }
}
