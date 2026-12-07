// <copyright file="PurchaseReturnJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Books the ledger entry of the credit note of a purchase return (Laravel "ProcurementService::recordReturnCreditNote"): the supplier
/// owes the value of the returned goods, so the entry debits the trade payables account (the line carries the supplier) and credits the
/// purchase expense account for the total of the return, dated the day the credit note is recorded (the date of the document when one
/// is linked). A linked supplier credit note that the ledger booked already (the posting of the received document) carries the
/// entry itself: the return links to it and nothing is booked twice. The entry goes through <see cref="LedgerSourcePoster"/>, so it
/// is booked once per return; a missing role account, fiscal period or lock refuses the credit note with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="context">The calendar of the tenant.</param>
public sealed class PurchaseReturnJournalPoster(
    LedgerSourcePoster poster,
    LedgerPostingAccounts roles,
    IRepository<PurchaseOrder> orders,
    FulfilmentContext context) : IPurchaseReturnJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PurchaseReturn purchaseReturn, PassiveInvoice? document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(purchaseReturn);
        return PostCoreAsync(purchaseReturn, document, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(PurchaseReturn purchaseReturn, PassiveInvoice? document, CancellationToken cancellationToken)
    {
        if (document?.GlJournalEntryId is { } booked)
        {
            return booked;
        }

        if (purchaseReturn.TotalAmount <= 0m)
        {
            return null;
        }

        var payables = await roles.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        var expense = await roles.RequireAsync(PostingAccountRoles.PurchaseExpense, cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(purchaseReturn.PurchaseOrderId, cancellationToken).ConfigureAwait(false);
        var currency = order?.Currency;
        var date = document?.Date ?? await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var label = $"Credit note of purchase return {purchaseReturn.ReturnNumber}";
        JournalPostingLine[] lines =
        [
            new()
            {
                AccountId = payables.Id,
                DebitAmount = purchaseReturn.TotalAmount,
                Currency = currency,
                Description = label,
                PartnerType = "supplier",
                PartnerId = purchaseReturn.SupplierId,
            },
            new() { AccountId = expense.Id, CreditAmount = purchaseReturn.TotalAmount, Currency = currency, Description = label },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.VendorCreditNoteSource, purchaseReturn.Id, date, label, lines, purchaseReturn.ReturnNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
