// <copyright file="GroupWorksheetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the worksheet arithmetic and of the export names.</summary>
public sealed class GroupWorksheetTests
{
    /// <summary>The translation difference is booked against the gain, and memo rows are in no balance.</summary>
    [Fact]
    public void Entity_AddsTheTranslationDifference()
    {
        var lines = new[]
        {
            Line("1000", "asset", "110", ic: null),
            Line("3000", "equity", "-100", ic: null),
            Line("1210", "asset", "7", "ic_in_transit"),
        };

        var balances = GroupWorksheetBalances.Entity(lines, 10m);

        Assert.Equal(-10m, balances["3300"]);
        Assert.False(balances.ContainsKey("1210"));
        Assert.Equal(0m, balances.Values.Sum());
    }

    /// <summary>Opening balances leave out intercompany rows, investments and the result.</summary>
    [Fact]
    public void AddOpening_LeavesOutTheEliminatedRows()
    {
        var opening = new Dictionary<string, decimal>(StringComparer.Ordinal);

        GroupWorksheetBalances.AddOpening(
            opening,
            [Line("1000", "asset", "100", ic: null), Line("1600", "asset", "5", ic: null), Line("4000", "revenue", "5", ic: null), Line("1100", "asset", "5", "ic_receivable")],
            0.5m);

        Assert.Equal(["1000"], opening.Keys);
        Assert.Equal(50m, opening["1000"]);
    }

    /// <summary>The phase of a journal chooses its column.</summary>
    /// <param name="phase">The phase.</param>
    /// <param name="column">The column.</param>
    [Theory]
    [InlineData("phase_1_reciprocal", "phase_1")]
    [InlineData("phase_2_deferred_tax", "phase_2")]
    [InlineData("phase_3_minority_interest", "phase_3")]
    [InlineData("gaap_adjustment", "gaap")]
    public void Column_FollowsThePhase(string phase, string column) => Assert.Equal(column, GroupWorksheetBalances.Column(phase));

    /// <summary>Exported texts cannot start a formula, and sheet names are accepted by Excel.</summary>
    [Fact]
    public void ExportNames_AreSafe()
    {
        Assert.Equal("'=1+1", GroupExportNames.Cell("=1+1"));
        Assert.Equal("'@x", GroupExportNames.Cell("@x"));
        Assert.Equal("plain", GroupExportNames.Cell("plain"));
        Assert.Equal(string.Empty, GroupExportNames.Cell(text: null));
        Assert.Equal("a-b-c", GroupExportNames.Sheet("a/b:c"));
        Assert.Equal(31, GroupExportNames.Sheet(new string('x', 40)).Length);
    }

    private static GroupStoredLine Line(string account, string nature, string amount, string? ic) =>
        new() { AccountCode = account, GroupAccountCode = account, Nature = nature, TranslatedBalance = amount, LocalBalance = amount, IcTag = ic };
}
