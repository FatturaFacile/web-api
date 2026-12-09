// <copyright file="GoodsReceiptJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

/// <summary>
/// Tests the accrual entry of a goods receipt.
/// </summary>
public sealed class GoodsReceiptJournalPosterTests
{
    private static readonly DateOnly Received = new(2026, 4, 15);

    private readonly PostingHarness _harness = new();

    /// <summary>
    /// The accepted goods raise the inventory against GR/IR on the day they were received.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_DebitsInventoryAndCreditsGrIrWithTheAcceptedValue()
    {
        var receipt = Receipt();

        var entryId = await Poster().PostAsync(receipt, [Line(receipt, accepted: 4m, rejected: 1m, cost: 12.5m)], CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.GoodsReceiptSource, receipt.Id, Received, "GR-RCV-1"), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, entry.EntryNumber));
        Assert.Equal((50m, -50m), (_harness.NetDebit(_harness.Account("1200")), _harness.NetDebit(_harness.Account("2010"))));
    }

    /// <summary>
    /// Rejected goods have no value to accrue.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_BooksNothingWhenNothingOfValueWasAccepted()
    {
        var receipt = Receipt();

        Assert.Null(await Poster().PostAsync(receipt, [Line(receipt, accepted: 0m, rejected: 2m, cost: 10m)], CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    /// <summary>
    /// Missing arguments are refused.
    /// </summary>
    /// <returns>The test task.</returns>
    [Fact]
    public async Task PostAsync_RejectsMissingArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAsync(Receipt(), null!, CancellationToken.None));
    }

    private static PurchaseReceipt Receipt() => new(Guid.NewGuid(), "RCV-1", Received, Guid.NewGuid());

    private static PurchaseReceiptLine Line(PurchaseReceipt receipt, decimal accepted, decimal rejected, decimal cost)
    {
        var line = new PurchaseReceiptLine(receipt.Id, Guid.NewGuid(), accepted + rejected, accepted, rejected);
        line.Value(cost, inspectionRequired: false);
        return line;
    }

    private GoodsReceiptJournalPoster Poster() => new(_harness.Poster, _harness.DefaultAccounts);
}
