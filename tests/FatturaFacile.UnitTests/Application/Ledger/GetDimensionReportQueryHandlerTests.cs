// <copyright file="GetDimensionReportQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetDimensionReportQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Fact]
    public async Task Handle_BuildsTheDimensionReport()
    {
        var project = Guid.NewGuid();
        _ = _harness.AddEntry(new DateOnly(2026, 3, 1), [new Leg(_harness.Cash, Debit: 10m), new Leg(_harness.Sales, Credit: 10m, ProjectId: project)]);

        var report = await Handler().Handle(new GetDimensionReportQuery { Dimension = "project", From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) }, CancellationToken.None);

        Assert.Equal(("project", project), (report.Dimension, Assert.Single(report.Rows).DimensionId));
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetDimensionReportQueryHandler Handler() => new(_harness.Dimensions);
}
