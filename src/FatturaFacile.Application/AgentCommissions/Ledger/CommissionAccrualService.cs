// <copyright file="CommissionAccrualService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// The commission ledger of the agents (Laravel "CommissionAccrualService"). Synchronising an invoice is idempotent and is the only
/// writer of the ledger. For an issued invoice it does two things: it accrues the entries (<see cref="CommissionAccruer"/>) and it
/// works out how much of each entry the agent may be paid (<see cref="CommissionEligibilityService"/>). Credit notes never create
/// entries: they reduce the effective commission of the invoice they correct. Each invoice is saved in a transaction of its own.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="entries">The ledger entries.</param>
/// <param name="accruer">The accrual of the entries.</param>
/// <param name="eligibility">The eligibility of the entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CommissionAccrualService(
    IRepository<Invoice> invoices,
    IRepository<CommissionEntry> entries,
    CommissionAccruer accruer,
    CommissionEligibilityService eligibility,
    IUnitOfWork unitOfWork)
{
    /// <summary>Synchronises the ledger with one invoice.</summary>
    /// <param name="invoiceId">The invoice, or the corrected invoice of a credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the ledger is saved.</returns>
    public async Task SyncInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = (await invoices.ListAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false)).SingleOrDefault();
        if (invoice is null)
        {
            return;
        }

        if (invoice.IsCreditNote)
        {
            if (invoice.RelatedInvoiceId is { } corrected)
            {
                await SyncInvoiceAsync(corrected, cancellationToken).ConfigureAwait(false);
            }

            return;
        }

        if (!CommissionInvoiceRules.CountedTypes.Contains(invoice.InvoiceType, StringComparer.Ordinal))
        {
            return;
        }

        var voided = CommissionInvoiceRules.IsVoid(invoice);
        if (!voided && !CommissionInvoiceRules.IsIssued(invoice))
        {
            return;
        }

        if (unitOfWork.HasActiveTransaction)
        {
            await SynchroniseAsync(invoice, voided, cancellationToken).ConfigureAwait(false);
            return;
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await SynchroniseAsync(invoice, voided, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Synchronises every invoice issued in a period.</summary>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many invoices were looked at.</returns>
    public async Task<int> SyncPeriodAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var counted = CommissionInvoiceRules.CountedTypes;
        var voidStatuses = CommissionInvoiceRules.VoidStatuses;
        var found = await invoices
            .ListAsync(i => i.Date >= from && i.Date <= to && counted.Contains(i.InvoiceType) && !voidStatuses.Contains(i.Status), cancellationToken)
            .ConfigureAwait(false);
        var ids = found.OrderBy(i => i.Date).ThenBy(i => i.Id.ToString(), StringComparer.Ordinal).Select(i => i.Id).ToList();
        foreach (var id in ids)
        {
            await SyncInvoiceAsync(id, cancellationToken).ConfigureAwait(false);
        }

        return ids.Count;
    }

    /// <summary>
    /// Re-reads the collections of every invoice whose commission is not fully released yet: a payment may have been reconciled or
    /// un-reconciled without any event reaching the module.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many invoices were looked at.</returns>
    public async Task<int> SyncOpenAsync(CancellationToken cancellationToken)
    {
        var waiting = EntryStatuses.Waiting;
        var open = await entries.ListAsync(e => waiting.Contains(e.Status), cancellationToken).ConfigureAwait(false);
        var ids = open.Select(e => e.InvoiceId).Distinct().OrderBy(id => id.ToString(), StringComparer.Ordinal).ToList();
        foreach (var id in ids)
        {
            await SyncInvoiceAsync(id, cancellationToken).ConfigureAwait(false);
        }

        return ids.Count;
    }

    private async Task SynchroniseAsync(Invoice invoice, bool voided, CancellationToken cancellationToken)
    {
        IReadOnlyList<CommissionEntry> created = [];
        if (!voided)
        {
            created = await accruer.AccrueAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        await eligibility.RefreshAsync(invoice, voided, created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
