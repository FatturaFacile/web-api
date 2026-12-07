// <copyright file="ExportAuditTrailQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportAuditTrailQueryHandlerTests
{
    private readonly ReportHarness _harness = new();

    [Theory]
    [InlineData(null)]
    [InlineData("csv")]
    public async Task Handle_AnswersAFileByDefault(string? format)
    {
        _harness.Ledger.Now = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 10m);

        var result = await Handler().Handle(Query(format), CancellationToken.None);

        Assert.True(result.IsFile);
        Assert.Equal("audit-trail-2026-03-10-2026-03-10.csv", result.File!.FileName);
        Assert.Single(result.Rows);
    }

    [Fact]
    public async Task Handle_JsonAnswersTheRowsWithoutAFile()
    {
        _harness.Ledger.Now = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);
        _ = _harness.AddPair(new DateOnly(2026, 3, 10), _harness.Cash, _harness.Sales, 10m);

        var result = await Handler().Handle(Query("json"), CancellationToken.None);

        Assert.False(result.IsFile);
        Assert.Equal("posted", Assert.Single(result.Rows).Event);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static ExportAuditTrailQuery Query(string? format) =>
        new() { From = new DateOnly(2026, 3, 10), To = new DateOnly(2026, 3, 10), Format = format };

    private ExportAuditTrailQueryHandler Handler() => new(_harness.Audit);
}
