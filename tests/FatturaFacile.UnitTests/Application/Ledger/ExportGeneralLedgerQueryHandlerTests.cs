// <copyright file="ExportGeneralLedgerQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportGeneralLedgerQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Theory]
    [InlineData(null)]
    [InlineData("csv")]
    public async Task Handle_WritesACsvFileByDefault(string? format)
    {
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 10), "sales_invoice", 100m);

        var outcome = await Handler().Handle(new ExportGeneralLedgerQuery(March, EndOfMarch, null, null, null, format), CancellationToken.None);

        Assert.Null(outcome.Data);
        Assert.Equal("general-ledger-2026-03-01-2026-03-31.csv", outcome.File!.FileName);
        Assert.Contains("total,,,,,,100.00,100.00", Encoding.UTF8.GetString(outcome.File.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_ReturnsTheListingAsJsonWhenAsked()
    {
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 10), "sales_invoice", 100m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 12), "customer_payment", 40m);

        var outcome = await Handler().Handle(new ExportGeneralLedgerQuery(March, EndOfMarch, null, GeneralLedgerSources.Invoices, "european", ExportGeneralLedgerQuery.JsonFormat), CancellationToken.None);

        Assert.Null(outcome.File);
        Assert.Equal(["10/03/2026", "10/03/2026"], outcome.Data!.Entries.Select(e => e.Date));
        Assert.Equal(new GeneralLedgerTotalsDto(2, 100m, 100m, 0m), outcome.Data.Totals);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportGeneralLedgerQueryHandler Handler() => new(_harness.Book);
}
