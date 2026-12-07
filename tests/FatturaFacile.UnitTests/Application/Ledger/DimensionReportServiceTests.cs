// <copyright file="DimensionReportServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DimensionReportServiceTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 12, 31);

    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task BuildAsync_ListsTheCostCentersByRevenueWithTheirResult()
    {
        var small = new CostCenter("CC-S", "Small");
        var big = new CostCenter("CC-B", "Big");
        _harness.Ledger.CostCenters.Items.Add(small);
        _harness.Ledger.CostCenters.Items.Add(big);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 10m), new Leg(_harness.Sales, Credit: 10m, CostCenterId: small.Id)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 100m), new Leg(_harness.Sales, Credit: 100m, CostCenterId: big.Id)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 2), [new Leg(_harness.Expense, Debit: 30m, CostCenterId: big.Id), new Leg(_harness.Cash, Credit: 30m)]);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 2), [new Leg(_harness.Cogs, Debit: 20m, CostCenterId: big.Id), new Leg(_harness.Cash, Credit: 20m)]);

        var report = await _harness.Dimensions.BuildAsync(ReportDimensions.CostCenter, From, To, CancellationToken.None);

        Assert.Equal(("cost_center", "EUR", "2026-01-01", "2026-12-31"), (report.Dimension, report.Currency, report.From, report.To));
        Assert.Equal(["CC-B", "CC-S"], report.Rows.Select(r => r.Code));
        Assert.Equal(["Big", "Small"], report.Rows.Select(r => r.Name));
        Assert.Equal(("100.0000", "50.0000", "50.0000"), (report.Rows[0].Revenue, report.Rows[0].Expenses, report.Rows[0].NetResult));
        Assert.Equal(("10.0000", "0.0000", "10.0000"), (report.Rows[1].Revenue, report.Rows[1].Expenses, report.Rows[1].NetResult));
        Assert.Equal(("110.0000", "50.0000", "60.0000"), (report.Totals.Revenue, report.Totals.Expenses, report.Totals.NetResult));
    }

    [Fact]
    public async Task BuildAsync_ListsTheProfitCentersWithTheirNames()
    {
        var center = new ProfitCenter("PC-1", "North");
        _harness.Ledger.ProfitCenters.Items.Add(center);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 10m), new Leg(_harness.Sales, Credit: 10m, ProfitCenterId: center.Id)]);

        var report = await _harness.Dimensions.BuildAsync(ReportDimensions.ProfitCenter, From, To, CancellationToken.None);

        Assert.Equal(("PC-1", "North"), (report.Rows[0].Code, report.Rows[0].Name));
    }

    [Fact]
    public async Task BuildAsync_AProjectHasNoCodeAndName()
    {
        var project = Guid.NewGuid();
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 10m), new Leg(_harness.Sales, Credit: 10m, ProjectId: project)]);

        var report = await _harness.Dimensions.BuildAsync(ReportDimensions.Project, From, To, CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal((project, null, null), (row.DimensionId, row.Code, row.Name));
    }

    [Fact]
    public async Task BuildAsync_WithoutPostingsIsEmpty()
    {
        var report = await _harness.Dimensions.BuildAsync(ReportDimensions.CostCenter, From, To, CancellationToken.None);

        Assert.Empty(report.Rows);
        Assert.Equal(("0.0000", "0.0000", "0.0000"), (report.Totals.Revenue, report.Totals.Expenses, report.Totals.NetResult));
    }

    [Fact]
    public async Task BuildAsync_EqualRevenueIsOrderedByCode()
    {
        var b = new CostCenter("CC-B", "B");
        var a = new CostCenter("CC-A", "A");
        _harness.Ledger.CostCenters.Items.Add(b);
        _harness.Ledger.CostCenters.Items.Add(a);
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 20m), new Leg(_harness.Sales, Credit: 10m, CostCenterId: b.Id), new Leg(_harness.Sales, Credit: 10m, CostCenterId: a.Id)]);

        var report = await _harness.Dimensions.BuildAsync(ReportDimensions.CostCenter, From, To, CancellationToken.None);

        Assert.Equal(["CC-A", "CC-B"], report.Rows.Select(r => r.Code));
    }

    [Fact]
    public async Task BuildAsync_RejectsANullDimension() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Dimensions.BuildAsync(null!, From, To, CancellationToken.None));
}
