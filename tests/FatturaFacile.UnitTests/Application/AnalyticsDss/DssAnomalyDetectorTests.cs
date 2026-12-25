// <copyright file="DssAnomalyDetectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticsDss;

namespace FatturaFacile.UnitTests.Application.AnalyticsDss;

/// <summary>Tests of the anomaly detector.</summary>
public sealed class DssAnomalyDetectorTests
{
    /// <summary>Every rule raises its alert, the most severe first.</summary>
    [Fact]
    public void Detect_RaisesEveryRule()
    {
        var alerts = DssAnomalyDetector.Detect(new DssAlertFacts
        {
            GrossMarginPct = 30m,
            PriorGrossMarginPct = 40m,
            DsoDays = 50m,
            PriorDsoDays = 40m,
            Customers = [(Guid.NewGuid(), "A", 90m), (Guid.NewGuid(), "B", 10m)],
            BudgetLines = [("cogs", 100m, 115m), ("opex", 100m, 105m)],
            Series = [("revenue", [10m, 11m, 10m, 11m, 10m, 100m])],
        });

        Assert.Equal(
            ["customer_concentration", "margin_erosion", "budget_overrun", "dso_spike", "statistical_outlier"],
            alerts.Select(a => a.Code));
        Assert.Equal(["CRITICAL", "CRITICAL", "WARNING", "WARNING", "WARNING"], alerts.Select(a => a.Severity));
        Assert.Equal("A", alerts[0].Context["label"]);
    }

    /// <summary>Figures within the thresholds raise nothing.</summary>
    [Fact]
    public void Detect_WithinThresholds_IsQuiet()
    {
        var alerts = DssAnomalyDetector.Detect(new DssAlertFacts
        {
            GrossMarginPct = 39m,
            PriorGrossMarginPct = 40m,
            Series = [("revenue", [5m, 5m, 5m, 5m, 5m, 50m]), ("ebitda", [1m, 2m])],
        });

        Assert.Empty(alerts);
    }
}
