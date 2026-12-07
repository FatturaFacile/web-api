// <copyright file="GetGeneralLedgerQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetGeneralLedgerQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsThePageTheTotalsAndThePagination()
    {
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 10), "sales_invoice", 100m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 12), "customer_payment", 40m);

        var page = await Handler().Handle(new GetGeneralLedgerQuery(March, EndOfMarch, null, null, "european", 2, 3), CancellationToken.None);

        Assert.Equal(["12/03/2026"], page.Entries.Select(e => e.Date));
        Assert.Equal(new GeneralLedgerTotalsDto(4, 140m, 140m, 0m), page.Totals);
        Assert.Equal(new GeneralLedgerPaginationDto(2, 3, 4, 2), page.Pagination);
    }

    [Fact]
    public async Task Handle_RestrictsTheListingByAccountAndSource()
    {
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 10), "sales_invoice", 100m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 12), "customer_payment", 40m);

        var page = await Handler().Handle(new GetGeneralLedgerQuery(March, EndOfMarch, "1100", GeneralLedgerSources.Payments, null, null, null), CancellationToken.None);

        Assert.Equal(("2026-03-12", 40m), (Assert.Single(page.Entries).Date, page.Totals.Debit));
        Assert.Equal(new GeneralLedgerPaginationDto(1, 50, 1, 1), page.Pagination);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetGeneralLedgerQueryHandler Handler() => new(_harness.Book);
}
