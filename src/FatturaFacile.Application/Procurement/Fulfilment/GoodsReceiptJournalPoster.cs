// <copyright file="GoodsReceiptJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the accrual of a goods receipt (Laravel "ProcurementAccountingListener::handleGoodsReceived"): debit merchandise
/// inventory, credit GR/IR clearing, with the accepted quantities at the unit cost of the receipt (accounting currency), dated the
/// day the goods were received. A missing or locked fiscal period refuses the receipt with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts, created on first use.</param>
public sealed class GoodsReceiptJournalPoster(LedgerSourcePoster poster, LedgerDefaultAccounts accounts) : IGoodsReceiptJournalPoster
{
    private const string EntryPrefix = "GR-";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(lines);
        return PostCoreAsync(receipt, lines, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(PurchaseReceipt receipt, IReadOnlyList<PurchaseReceiptLine> lines, CancellationToken cancellationToken)
    {
        var value = Math.Round(lines.Sum(l => l.QuantityAccepted * (l.UnitCost ?? 0m)), 4, MidpointRounding.AwayFromZero);
        if (value <= 0m)
        {
            return null;
        }

        var inventory = await accounts.InventoryAsync(cancellationToken).ConfigureAwait(false);
        var clearing = await accounts.GrIrClearingAsync(cancellationToken).ConfigureAwait(false);
        JournalPostingLine[] entryLines =
        [
            new() { AccountId = inventory, DebitAmount = value, Description = $"Inventory Receipt: {receipt.SupplierDeliveryNoteRef}" },
            new() { AccountId = clearing, CreditAmount = value, Description = "GR/IR Clearing Liability" },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.GoodsReceiptSource,
                receipt.Id,
                receipt.ReceivedDate,
                $"GR/IR Accrual for Receipt {receipt.ReceiptNumber}",
                entryLines,
                receipt.ReceiptNumber,
                EntryPrefix + receipt.ReceiptNumber),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
