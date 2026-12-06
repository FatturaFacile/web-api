// <copyright file="ReceivableReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Settles the open items of the receivables (Laravel "ReceivableReconciliationService"): allocates payments, credit notes,
/// write-offs, discounts and debit adjustments, reverses allocations, mirrors the payments recorded on the invoices, opens
/// and closes disputes and derives the open amount and the status of an item from its live allocations.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="settlements">The allocations.</param>
/// <param name="ledger">The customer ledger entries.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="applications">The credit note applications.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceivableReconciler(
    IRepository<ReceivableOpenItem> items,
    IRepository<ReceivableSettlement> settlements,
    IRepository<CustomerLedgerEntry> ledger,
    IRepository<Invoice> invoices,
    IRepository<InvoiceCreditApplication> applications,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    private const string AmountField = "amount";
    private const string ItemField = "receivable_item_id";
    private const string SourceField = "source_id";
    private const string AllocationField = "allocation";

    private static readonly string[] PaidLikeTypes = ["payment", "credit_note", "discount"];

    /// <summary>
    /// Allocates one settlement to an open item and recomputes the item.
    /// </summary>
    /// <param name="input">The allocation.</param>
    /// <param name="userId">The user who allocates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored allocation.</returns>
    /// <exception cref="EntityNotFoundException">The item does not exist.</exception>
    /// <exception cref="RequestValidationException">The allocation breaks a rule (amount, open item, source).</exception>
    public Task<ReceivableSettlement> AllocateAsync(AllocationInput input, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return AllocateCoreAsync(input, userId, cancellationToken);
    }

    /// <summary>
    /// Allocates several settlements; the caller runs it inside one transaction so that all of them apply or none does.
    /// </summary>
    /// <param name="inputs">The allocations.</param>
    /// <param name="userId">The user who allocates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored allocations, in order.</returns>
    public Task<IReadOnlyList<ReceivableSettlement>> AllocateManyAsync(IReadOnlyList<AllocationInput> inputs, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return AllocateManyCoreAsync(inputs, userId, cancellationToken);
    }

    /// <summary>
    /// Reverses an allocation and recomputes its item; the mirror of an invoice payment cannot be reversed.
    /// </summary>
    /// <param name="allocationId">The allocation.</param>
    /// <param name="userId">The user who reverses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversed allocation.</returns>
    /// <exception cref="EntityNotFoundException">The allocation does not exist.</exception>
    /// <exception cref="RequestValidationException">It is already reversed, mirrors the invoice, or reopening the item would exceed it.</exception>
    public async Task<ReceivableSettlement> ReverseAsync(Guid allocationId, Guid? userId, CancellationToken cancellationToken)
    {
        var allocation = await settlements.GetByIdAsync(allocationId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableSettlement), allocationId);
        if (allocation.IsReversed)
        {
            throw RequestValidationException.ForField(AllocationField, "The allocation was already reversed.");
        }

        if (string.Equals(allocation.Origin, ReceivableSettlement.OriginSync, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(AllocationField, "The allocation mirrors a payment of the invoice: reverse the payment instead.");
        }

        var item = await items.GetByIdAsync(allocation.ReceivableItemId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableOpenItem), allocation.ReceivableItemId);
        if (allocation.Amount < 0m && Math.Abs(allocation.Amount) > item.OpenAmount)
        {
            throw RequestValidationException.ForField(AllocationField, "The allocation exceeds the open amount.");
        }

        allocation.Reverse(clock.UtcNow, userId);
        settlements.Update(allocation);
        _ = await RecomputeCoreAsync(item, cancellationToken).ConfigureAwait(false);
        return allocation;
    }

    /// <summary>
    /// Aligns the "sync" allocations of an item with the amount paid on its invoice installment.
    /// </summary>
    /// <param name="item">The open item (a tracked instance).</param>
    /// <param name="paid">The amount paid on the installment.</param>
    /// <param name="valueDate">The value date of a new mirror allocation; today when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is up to date.</returns>
    public Task MirrorPaidTotalAsync(ReceivableOpenItem item, decimal paid, DateOnly? valueDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return MirrorCoreAsync(item, paid, valueDate, cancellationToken);
    }

    /// <summary>
    /// Opens or clears the dispute of an open item and recomputes it.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="disputed">Whether the item is disputed.</param>
    /// <param name="reason">The reason of the dispute.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recomputed item.</returns>
    /// <exception cref="EntityNotFoundException">The item does not exist.</exception>
    /// <exception cref="RequestValidationException">The item is not open and cannot be disputed.</exception>
    public async Task<ReceivableOpenItem> SetDisputedAsync(Guid itemId, bool disputed, string? reason, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableOpenItem), itemId);
        if (disputed && !item.IsOpen)
        {
            throw RequestValidationException.ForField(ItemField, "The receivable item is not open.");
        }

        item.SetDispute(disputed, reason, clock.UtcNow);
        return await RecomputeCoreAsync(item, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Derives the open amount, the status and the value date of an item from its live allocations.
    /// </summary>
    /// <param name="item">The item (a tracked instance).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item.</returns>
    public Task<ReceivableOpenItem> RecomputeAsync(ReceivableOpenItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return RecomputeCoreAsync(item, cancellationToken);
    }

    /// <summary>
    /// Lists the payments of a customer that are not tied to an invoice and still have an amount to allocate.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments, in ledger order.</returns>
    public async Task<IReadOnlyList<UnreconciledPaymentDto>> UnreconciledPaymentsAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var entries = await ledger.ListAsync(
            e => e.CustomerId == customerId && e.EntryType == CustomerLedgerEntry.TypePayment && e.InvoiceId == null,
            cancellationToken).ConfigureAwait(false);
        var ids = entries.Select(e => (Guid?)e.Id).ToList();
        var allocations = await settlements.ListAsync(
            s => s.SourceType == "payment" && s.ReversedAt == null && ids.Contains(s.SourceId),
            cancellationToken).ConfigureAwait(false);
        List<UnreconciledPaymentDto> rows = [];
        foreach (var entry in entries.OrderBy(e => e.EntryDate).ThenBy(e => e.CreatedAt))
        {
            var allocated = SumOf(allocations.Where(s => s.SourceId == entry.Id));
            var left = DocumentTotalsCalculator.Round(entry.CreditAmount - allocated);
            if (left > 0m)
            {
                rows.Add(new UnreconciledPaymentDto(entry.Id, entry.DocumentReference, entry.EntryDate, entry.Currency, DocumentTotalsCalculator.Round(entry.CreditAmount), left));
            }
        }

        return rows;
    }

    private static void AssertCanSettle(ReceivableOpenItem item, decimal settled)
    {
        if (!item.IsOpen)
        {
            throw RequestValidationException.ForField(ItemField, "The receivable item is not open.");
        }

        if (settled > item.OpenAmount)
        {
            throw RequestValidationException.ForField(AmountField, "The allocation exceeds the open amount.");
        }
    }

    private static decimal SumOf(IEnumerable<ReceivableSettlement> rows) =>
        DocumentTotalsCalculator.Round(rows.Sum(s => s.Amount));

    private static bool IsOrigin(ReceivableSettlement settlement, string origin) =>
        string.Equals(settlement.Origin, origin, StringComparison.Ordinal);

    private static ReceivableStatus StatusOf(ReceivableOpenItem item, decimal open, decimal writtenOff, decimal paidLike) =>
        (open > 0m, item.DisputedAt is not null, open < item.OriginalAmount) switch
        {
            (true, true, _) => ReceivableStatus.Disputed,
            (true, false, true) => ReceivableStatus.PartiallyPaid,
            (true, false, false) => ReceivableStatus.Open,
            _ => writtenOff > 0m && writtenOff >= paidLike ? ReceivableStatus.WrittenOff : ReceivableStatus.Paid,
        };

    private static string? Limit(string? value, int maxLength)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed[..Math.Min(trimmed.Length, maxLength)];
    }

    private async Task<ReceivableSettlement> AllocateCoreAsync(AllocationInput input, Guid? userId, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(input.ReceivableItemId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableOpenItem), input.ReceivableItemId);
        var requested = DocumentTotalsCalculator.Round(input.Amount);
        var type = ReceivablesWire.ParseAllocationType(input.Type);
        if (requested <= 0m)
        {
            throw RequestValidationException.ForField(AmountField, "The allocation amount must be greater than zero.");
        }

        if (type != AllocationType.DebitAdjustment)
        {
            AssertCanSettle(item, requested);
        }

        if (type == AllocationType.CreditNote)
        {
            await AssertCreditNoteCoversAsync(item, input.SourceId, requested, cancellationToken).ConfigureAwait(false);
        }
        else if (type == AllocationType.Payment && input.SourceId is { } entryId)
        {
            await AssertPaymentCoversAsync(item, entryId, requested, cancellationToken).ConfigureAwait(false);
        }

        var allocation = new ReceivableSettlement(
            item.Id,
            type.ToWire(),
            ReceivableSettlement.OriginManual,
            type == AllocationType.DebitAdjustment ? -requested : requested,
            input.ValueDate);
        allocation.Record(input.SourceId, Limit(input.Reference, ReceivableSettlement.ReferenceMaxLength), input.Notes, userId);
        allocation.AssignTenant(item.TenantId);
        await settlements.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        _ = await RecomputeCoreAsync(item, cancellationToken).ConfigureAwait(false);
        return allocation;
    }

    private async Task<IReadOnlyList<ReceivableSettlement>> AllocateManyCoreAsync(IReadOnlyList<AllocationInput> inputs, Guid? userId, CancellationToken cancellationToken)
    {
        List<ReceivableSettlement> created = [];
        foreach (var input in inputs)
        {
            created.Add(await AllocateCoreAsync(input, userId, cancellationToken).ConfigureAwait(false));
        }

        return created;
    }

    private async Task MirrorCoreAsync(ReceivableOpenItem item, decimal paid, DateOnly? valueDate, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var live = await LiveAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var mirrored = live.Where(s => IsOrigin(s, ReceivableSettlement.OriginSync)).ToList();
        var synced = SumOf(mirrored);
        if (paid == synced)
        {
            _ = await RecomputeCoreAsync(item, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (paid < synced)
        {
            await ReverseAllAsync(mirrored, cancellationToken).ConfigureAwait(false);
            synced = 0m;
        }

        var manual = SumOf(live.Where(s => IsOrigin(s, ReceivableSettlement.OriginManual)));
        var delta = Math.Min(paid - synced, item.OriginalAmount - (synced + manual));
        if (delta > 0m)
        {
            var allocation = new ReceivableSettlement(
                item.Id,
                AllocationType.Payment.ToWire(),
                ReceivableSettlement.OriginSync,
                DocumentTotalsCalculator.Round(delta),
                valueDate ?? DateOnly.FromDateTime(clock.UtcNow));
            allocation.Record(item.InvoiceId, item.DocumentNumber, notes: null, allocatedBy: null);
            allocation.AssignTenant(item.TenantId);
            await settlements.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        }

        _ = await RecomputeCoreAsync(item, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ReceivableOpenItem> RecomputeCoreAsync(ReceivableOpenItem item, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var live = await LiveAsync(item.Id, cancellationToken).ConfigureAwait(false);
        var open = Math.Max(0m, DocumentTotalsCalculator.Round(item.OriginalAmount - SumOf(live)));
        var writtenOff = SumOf(live.Where(s => string.Equals(s.SourceType, AllocationType.WriteOff.ToWire(), StringComparison.Ordinal)));
        var paidLike = SumOf(live.Where(s => PaidLikeTypes.Contains(s.SourceType, StringComparer.Ordinal)));
        DateOnly? latest = live.Count == 0 ? null : live.Max(s => s.ValueDate);
        item.ApplyBalance(open, StatusOf(item, open, writtenOff, paidLike), latest);
        items.Update(item);
        return item;
    }

    private Task<IReadOnlyList<ReceivableSettlement>> LiveAsync(Guid itemId, CancellationToken cancellationToken) =>
        settlements.ListAsync(s => s.ReceivableItemId == itemId && s.ReversedAt == null, cancellationToken);

    private async Task ReverseAllAsync(IEnumerable<ReceivableSettlement> rows, CancellationToken cancellationToken)
    {
        foreach (var id in rows.Select(s => s.Id).ToList())
        {
            var tracked = await settlements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            tracked?.Reverse(clock.UtcNow, by: null);
        }
    }

    private async Task AssertPaymentCoversAsync(ReceivableOpenItem item, Guid entryId, decimal settled, CancellationToken cancellationToken)
    {
        var left = (await UnreconciledPaymentsAsync(item.CustomerId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(p => p.LedgerEntryId == entryId)
            ?? throw RequestValidationException.ForField(SourceField, "The payment is not available for allocation.");
        if (settled > left.Unallocated)
        {
            throw RequestValidationException.ForField(AmountField, "The allocation exceeds the unallocated amount of the payment.");
        }
    }

    private async Task AssertCreditNoteCoversAsync(ReceivableOpenItem item, Guid? creditNoteId, decimal settled, CancellationToken cancellationToken)
    {
        var creditNote = creditNoteId is { } id
            ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        if (creditNote is not { IsCreditNote: true } || creditNote.ContactId != item.CustomerId)
        {
            throw RequestValidationException.ForField(SourceField, "The credit note is not valid for this customer.");
        }

        var appliedRows = await applications.ListAsync(a => a.CreditNoteId == creditNote.Id, cancellationToken).ConfigureAwait(false);
        var allocatedRows = await settlements.ListAsync(
            s => s.SourceType == "credit_note" && s.SourceId == creditNote.Id && s.ReversedAt == null,
            cancellationToken).ConfigureAwait(false);
        var available = creditNote.TotalGross - appliedRows.Sum(a => a.AppliedAmount) - allocatedRows.Sum(s => s.Amount);
        if (settled > available)
        {
            throw RequestValidationException.ForField(AmountField, "The allocation exceeds the amount still available on the credit note.");
        }
    }
}
