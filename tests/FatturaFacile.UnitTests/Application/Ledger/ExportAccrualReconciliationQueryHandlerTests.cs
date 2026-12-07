// <copyright file="ExportAccrualReconciliationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportAccrualReconciliationQueryHandlerTests
{
    private readonly AccrualHarness _harness = new();

    [Theory]
    [InlineData(null, AccrualReconciliationExporter.CsvContentType)]
    [InlineData("csv", AccrualReconciliationExporter.CsvContentType)]
    [InlineData("xlsx", AccrualReconciliationExporter.XlsxContentType)]
    public async Task Handle_ExportsInTheRequestedFormatAndDefaultsToCsv(string? format, string contentType)
    {
        var file = await new ExportAccrualReconciliationQueryHandler(_harness.Exporter).Handle(new ExportAccrualReconciliationQuery { Format = format }, CancellationToken.None);

        Assert.Equal(contentType, file.ContentType);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ExportAccrualReconciliationQueryHandler(_harness.Exporter).Handle(null!, CancellationToken.None));
}
