// <copyright file="PurchaseReturnJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

/// <summary>
/// Tests the ledger entry of goods returned to a supplier.
/// </summary>
public sealed class PurchaseReturnJournalPosterTests
{
    private static readonly DateOnly ReturnDate = new(2026, 6, 20);

    private readonly PostingHarness _harness = new();
    private readonly InMemoryRepository<PurchaseReceiptLine> _receiptLines = new();

    /// <summary>
    /// The goods leave at the value they were received at, whatever the order price.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_DebitsTheGrIrClearingAndCreditsInventoryAtTheReceivedCost()
    {
        var purchaseReturn = Return();
        var line = Line(purchaseReturn, quantity: 3m, unitPrice: 10m, unitCost: 11m);

        var entryId = await Poster().PostAsync(purchaseReturn, [line], CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.PurchaseReturnSource, purchaseReturn.Id, ReturnDate, "RTV-RET-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.EntryNumber));
        Assert.Equal((33m, -33m), (_harness.NetDebit(_harness.Account("2010")), _harness.NetDebit(_harness.Account("1200"))));
    }

    /// <summary>
    /// A receipt line without a cost falls back to the price of the return line.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_UsesThePriceOfTheLineWhenTheReceiptHasNoCost()
    {
        var purchaseReturn = Return();
        var unlinked = new PurchaseReturnLine(purchaseReturn.Id, Guid.NewGuid(), 1m, 7m, 7m);

        _ = await Poster().PostAsync(purchaseReturn, [Line(purchaseReturn, 2m, 10m, unitCost: null), unlinked], CancellationToken.None);

        Assert.Equal(27m, _harness.NetDebit(_harness.Account("2010")));
    }

    /// <summary>
    /// A repeated posting answers the entry that exists.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_BooksAReturnOnlyOnce()
    {
        var purchaseReturn = Return();
        var line = Line(purchaseReturn, 3m, 10m, 10m);

        var first = await Poster().PostAsync(purchaseReturn, [line], CancellationToken.None);
        var second = await Poster().PostAsync(purchaseReturn, [line], CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// Goods without value book nothing.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_BooksNothingForGoodsWithoutValue() =>
        Assert.Null(await Poster().PostAsync(Return(), [], CancellationToken.None));

    /// <summary>
    /// Missing arguments are refused.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_RejectsMissingArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(Return(), null!, CancellationToken.None));
    }

    private static PurchaseReturn Return() => new(Guid.NewGuid(), Guid.NewGuid(), "RET-1", ReturnDate, Guid.NewGuid());

    private PurchaseReturnLine Line(PurchaseReturn purchaseReturn, decimal quantity, decimal unitPrice, decimal? unitCost)
    {
        var received = new PurchaseReceiptLine(Guid.NewGuid(), Guid.NewGuid(), quantity, quantity, 0m);
        if (unitCost is { } cost)
        {
            received.Value(cost, inspectionRequired: false);
        }

        _receiptLines.Items.Add(received);
        var line = new PurchaseReturnLine(purchaseReturn.Id, received.PurchaseOrderLineId, quantity, unitPrice, quantity * unitPrice);
        line.Describe(received.Id, null);
        return line;
    }

    private PurchaseReturnJournalPoster Poster() => new(_harness.Poster, _harness.DefaultAccounts, _receiptLines);
}
