// <copyright file="PurchaseReturnJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the goods returned to a supplier (Laravel "ProcurementLedgerService::postSupplierReturn"): the GR/IR clearing accrued at
/// receipt is debited and merchandise inventory is credited with the value the goods were received at (the unit cost of the receipt
/// line, accounting currency), dated the return date. A
/// missing or locked fiscal period refuses the return with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts, created on first use.</param>
/// <param name="receiptLines">The goods receipt lines the goods came in with.</param>
public sealed class PurchaseReturnJournalPoster(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts,
    IRepository<PurchaseReceiptLine> receiptLines) : IPurchaseReturnJournalPoster
{
    private const string EntryPrefix = "RTV-";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PurchaseReturn purchaseReturn, IReadOnlyList<PurchaseReturnLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(purchaseReturn);
        ArgumentNullException.ThrowIfNull(lines);
        return PostCoreAsync(purchaseReturn, lines, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(PurchaseReturn purchaseReturn, IReadOnlyList<PurchaseReturnLine> lines, CancellationToken cancellationToken)
    {
        var ids = lines.Select(l => l.PurchaseReceiptLineId).OfType<Guid>().ToList();
        var received = (await receiptLines.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.UnitCost);
        var stockValue = lines.Sum(l =>
        {
            var cost = l.PurchaseReceiptLineId is { } id ? received.GetValueOrDefault(id) : null;
            return Math.Round(l.QuantityReturned * (cost ?? l.UnitPrice), 2, MidpointRounding.AwayFromZero);
        });
        if (stockValue <= 0m)
        {
            return null;
        }

        var inventory = await accounts.InventoryAsync(cancellationToken).ConfigureAwait(false);
        var clearing = await accounts.GrIrClearingAsync(cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] entryLines =
        [
            new() { AccountId = clearing, DebitAmount = stockValue, Description = "GR/IR clearing reduced by the return" },
            new() { AccountId = inventory, CreditAmount = stockValue, Description = "Inventory returned to supplier" },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.PurchaseReturnSource,
                purchaseReturn.Id,
                purchaseReturn.ReturnDate,
                $"Return to supplier {purchaseReturn.ReturnNumber}",
                entryLines,
                purchaseReturn.ReturnNumber,
                EntryPrefix + purchaseReturn.ReturnNumber),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
