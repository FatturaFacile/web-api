// <copyright file="WipValuationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.ControlTower;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The work in progress valuation under the Swiss and Italian standards.</summary>
public sealed class WipValuationTests
{
    /// <summary>Switzerland values the contract at the percentage of completion and books the asset against the revenue.</summary>
    [Fact]
    public void Swiss_PercentageOfCompletion_BooksTheAsset()
    {
        var result = WipValuation.Calculate("ch", Input("poc_cost_to_cost", 1000m, 250m, 500m, 100m));

        Assert.Equal(WipValuation.SwissFer22, result.Standard);
        Assert.Equal(50m, result.PocPct);
        Assert.Equal(500m, result.RecognizedRevenue);
        Assert.Equal(400m, result.AccruedWipAsset);
        Assert.Equal(0m, result.DeferredRevenueLiability);
        Assert.Equal(0m, result.OnerousLossProvision);
        Assert.Equal(["1280", "3400"], result.JournalLines.Select(l => l.AccountCode));
        Assert.Equal(result.JournalLines.Sum(l => l.Debit), result.JournalLines.Sum(l => l.Credit));
        Assert.Equal("CH", result.TaxSchedule["jurisdiction"]);
    }

    /// <summary>Over-billing is a liability, and a contract that costs more than it earns carries a loss provision.</summary>
    [Fact]
    public void Swiss_OverBilledLossMaking_BooksLiabilityAndProvision()
    {
        var result = WipValuation.Calculate("CH", Input("poc_cost_to_cost", 300m, 100m, 500m, 200m));

        Assert.Equal(20m, result.PocPct);
        Assert.Equal(60m, result.RecognizedRevenue);
        Assert.Equal(0m, result.AccruedWipAsset);
        Assert.Equal(140m, result.DeferredRevenueLiability);
        Assert.Equal(200m, result.OnerousLossProvision);
        Assert.Equal(["3400", "2300", "4900", "2330"], result.JournalLines.Select(l => l.AccountCode));
        Assert.Equal(result.JournalLines.Sum(l => l.Debit), result.JournalLines.Sum(l => l.Credit));
    }

    /// <summary>A completed contract recognizes the cost until it is done, then the whole revenue.</summary>
    [Fact]
    public void Swiss_CompletedContract_RecognizesCostThenRevenue()
    {
        var open = WipValuation.Calculate("CH", Input("completed_contract", 1000m, 100m, 500m, 0m));
        var done = WipValuation.Calculate("CH", Input("infra_annual_cost", 1000m, 500m, 500m, 0m));

        Assert.Equal(100m, open.RecognizedRevenue);
        Assert.Equal(100m, done.PocPct);
        Assert.Equal(1000m, done.RecognizedRevenue);
    }

    /// <summary>Italy values long contracts cost to cost (article 93) and short ones at cost (article 92).</summary>
    [Fact]
    public void Italian_PicksTheArticleOfTheContract()
    {
        var longContract = WipValuation.Calculate("IT", Input("completed_contract", 1000m, 250m, 500m, 100m, ultra: true));
        var shortContract = WipValuation.Calculate("IT", Input("completed_contract", 1000m, 250m, 500m, 100m, ultra: false));
        var shortPoc = WipValuation.Calculate("IT", Input("poc_cost_to_cost", 1000m, 250m, 500m, 100m, ultra: false));

        Assert.Equal(WipValuation.ItalianArt93, longContract.Standard);
        Assert.Equal(500m, longContract.RecognizedRevenue);
        Assert.Equal("1310", longContract.JournalLines[0].AccountCode);
        Assert.Equal(WipValuation.ItalianArt92, shortContract.Standard);
        Assert.Equal(250m, shortContract.RecognizedRevenue);
        Assert.Equal("1300", shortContract.JournalLines[0].AccountCode);
        Assert.Equal(WipValuation.ItalianArt93, shortPoc.Standard);
        Assert.Equal("IT", shortPoc.TaxSchedule["jurisdiction"]);
    }

    /// <summary>Italy books the advances and the provision for foreseeable losses.</summary>
    [Fact]
    public void Italian_OverBilledLossMaking_BooksAdvanceAndProvision()
    {
        var result = WipValuation.Calculate("IT", Input("poc_cost_to_cost", 300m, 100m, 500m, 200m));

        Assert.Equal(140m, result.DeferredRevenueLiability);
        Assert.Equal(200m, result.OnerousLossProvision);
        Assert.Equal(["4110", "2410", "5810", "2610"], result.JournalLines.Select(l => l.AccountCode));
        Assert.Equal(result.JournalLines.Sum(l => l.Debit), result.JournalLines.Sum(l => l.Credit));
    }

    /// <summary>Without an estimate at completion the percentage of completion is zero and negative inputs count as zero.</summary>
    [Fact]
    public void Calculate_WithoutEstimate_HasNoProgress()
    {
        var result = WipValuation.Calculate("CH", Input("poc_cost_to_cost", -10m, -5m, 0m, -1m));

        Assert.Equal(0m, result.PocPct);
        Assert.Equal(0m, result.RecognizedRevenue);
        Assert.Empty(result.JournalLines);
    }

    private static WipInput Input(string method, decimal revenue, decimal actual, decimal eac, decimal billed, bool ultra = true) =>
        new(method, revenue, actual, eac, billed, ultra, "2026-06-30");
}
