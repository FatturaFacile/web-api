// <copyright file="GeneralLedgerReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GeneralLedgerReaderTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    private readonly CountryReturnHarness _harness = new();

    [Fact]
    public async Task EntriesAsync_ListsTheLinesOfThePostedJournalsInOrder()
    {
        await SeedAsync();

        var entries = await _harness.Book.EntriesAsync(March, EndOfMarch, null, null, CancellationToken.None);

        Assert.Equal(6, entries.Count);
        Assert.Equal(
            [new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 12), new DateOnly(2026, 3, 12), new DateOnly(2026, 3, 15), new DateOnly(2026, 3, 15)],
            entries.Select(e => e.PostingDate));
        Assert.Equal(["1100", "4000", "1100", "4000", "1100", "4000"], entries.Select(e => e.AccountCode));
        Assert.Equal(["sales_invoice", "sales_invoice", "customer_payment", "customer_payment", null, null], entries.Select(e => e.Source));
        Assert.Equal((100m, 0m, "Sale"), (entries[0].Debit, entries[0].Credit, entries[0].Description));
        Assert.Equal((0m, 100m), (entries[1].Debit, entries[1].Credit));
        Assert.False(string.IsNullOrEmpty(entries[1].AccountName));
    }

    [Fact]
    public async Task EntriesAsync_CanBeRestrictedToAnAccount()
    {
        await SeedAsync();

        var entries = await _harness.Book.EntriesAsync(March, EndOfMarch, "4000", GeneralLedgerSources.All, CancellationToken.None);

        Assert.Equal(3, entries.Count);
        Assert.All(entries, e => Assert.Equal("4000", e.AccountCode));
    }

    [Theory]
    [InlineData(GeneralLedgerSources.Invoices, 2)]
    [InlineData(GeneralLedgerSources.Payments, 2)]
    [InlineData(GeneralLedgerSources.Banking, 0)]
    public async Task EntriesAsync_CanBeRestrictedToAKindOfSource(string source, int count)
    {
        await SeedAsync();

        var entries = await _harness.Book.EntriesAsync(March, EndOfMarch, null, source, CancellationToken.None);

        Assert.Equal(count, entries.Count);
    }

    [Fact]
    public async Task EntriesAsync_LeavesOutDraftsAndOtherDays()
    {
        await SeedAsync();

        var entries = await _harness.Book.EntriesAsync(new DateOnly(2026, 3, 11), new DateOnly(2026, 3, 14), null, null, CancellationToken.None);

        Assert.Equal(2, entries.Count);
        Assert.All(entries, e => Assert.Equal(new DateOnly(2026, 3, 12), e.PostingDate));
    }

    private async Task SeedAsync()
    {
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 15), null, 30m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 10), "sales_invoice", 100m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 3, 12), "customer_payment", 50m);
        _ = await _harness.PostFromAsync(new DateOnly(2026, 4, 2), "sales_invoice", 70m);
        _ = await _harness.PostDraftAsync(new DateOnly(2026, 3, 11));
    }
}
