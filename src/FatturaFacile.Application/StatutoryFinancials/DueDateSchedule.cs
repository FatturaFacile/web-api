// <copyright file="DueDateSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the open receivables and payables by due date.</summary>
/// <param name="receivables">The receivable items.</param>
/// <param name="payables">The payable items.</param>
public sealed class DueDateSchedule(IRepository<ReceivableOpenItem> receivables, IRepository<PayableOpenItem> payables)
{
    /// <summary>Gets the maturities.</summary>
    /// <param name="asOf">The balance sheet date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receivables, the payables and the payables due within six months.</returns>
    public async Task<(MaturityBuckets Receivables, MaturityBuckets Payables, decimal PayablesDueSixMonths)> MaturitiesAsync(
        DateOnly asOf,
        CancellationToken cancellationToken)
    {
        var open = await receivables.ListAsync(i => i.OpenAmount > 0m, cancellationToken).ConfigureAwait(false);
        var owed = await payables.ListAsync(i => i.OpenAmount > 0m, cancellationToken).ConfigureAwait(false);
        var incoming = new MaturityBuckets();
        foreach (var item in open.Where(i => i.Status is not ("paid" or "closed" or "cancelled" or "written_off")))
        {
            incoming.Add(asOf, item.DueDate, item.OpenAmount);
        }

        var outgoing = new MaturityBuckets();
        var soon = 0m;
        foreach (var item in owed.Where(i => i.Status is not ("paid" or "closed" or "cancelled")))
        {
            outgoing.Add(asOf, item.DueDate, item.OpenAmount);
            soon += item.DueDate <= asOf.AddMonths(6) ? item.OpenAmount : 0m;
        }

        return (incoming, outgoing, soon);
    }
}
