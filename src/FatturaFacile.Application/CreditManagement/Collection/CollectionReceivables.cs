// <copyright file="CollectionReceivables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Collection;

/// <summary>
/// Reads what the collection side needs from the receivables (Laravel "ReceivablesLookupInterface::openInvoices"): the issued
/// invoices of a customer with something still to collect, with what is still due on each one.
/// </summary>
/// <param name="synchronizer">Keeps the open items aligned with the invoices.</param>
/// <param name="items">The reader of the open items.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CollectionReceivables(ReceivableItemSynchronizer synchronizer, ReceivableAgingReader items, IUnitOfWork unitOfWork)
{
    /// <summary>Lists the invoices of a customer that still have something to collect, the oldest due date first.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices.</returns>
    public async Task<IReadOnlyList<OpenInvoice>> OpenInvoicesAsync(Guid customerId, CancellationToken cancellationToken)
    {
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var open = await items.OpenItemsAsync(customerId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. open
                .Where(i => i.InvoiceId.HasValue)
                .GroupBy(i => i.InvoiceId!.Value)
                .Select(group => new OpenInvoice(
                    group.Key,
                    customerId,
                    group.Select(i => i.DocumentNumber).FirstOrDefault(number => !string.IsNullOrEmpty(number)) ?? string.Empty,
                    group.Min(i => i.DueDate),
                    group.First().Currency,
                    ReceivablesMath.Round(group.Sum(i => i.OpenAmount))))
                .OrderBy(i => i.DueOn)
                .ThenBy(i => i.Number, StringComparer.Ordinal),
        ];
    }
}
