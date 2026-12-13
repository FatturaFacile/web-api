// <copyright file="InstallmentPortfolio.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The open installments of the issued customer invoices that no effect covers and no remittance holds (Laravel "InstallmentPortfolio"). The
/// collections of an invoice are applied to its earliest installments first.
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="installments">The installments.</param>
/// <param name="allocations">The allocations of the effects.</param>
/// <param name="remitted">The receivables of the remittances.</param>
public sealed class InstallmentPortfolio(
    IRepository<Invoice> invoices,
    IRepository<InvoiceInstallment> installments,
    IRepository<EffectAllocation> allocations,
    IRepository<CollectionRemittanceItem> remitted)
{
    private const int Limit = 500;

    /// <summary>Reads the open installments, earliest due first.</summary>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="currency">The currency to keep.</param>
    /// <param name="dueFrom">The first due date to keep.</param>
    /// <param name="dueTo">The last due date to keep.</param>
    /// <param name="installmentId">The installment to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installments.</returns>
    public async Task<IReadOnlyList<OpenInstallment>> OpenAsync(Guid? customerId, string? currency, DateOnly? dueFrom, DateOnly? dueTo, Guid? installmentId, CancellationToken cancellationToken)
    {
        Guid? onlyInvoice = null;
        if (installmentId is { } wanted)
        {
            var single = await installments.GetByIdAsync(wanted, cancellationToken).ConfigureAwait(false);
            if (single is null)
            {
                return [];
            }

            onlyInvoice = single.InvoiceId;
        }

        string[] unpaid = [InvoiceStatuses.Unpaid, InvoiceStatuses.PartiallyPaid];
        var found = await invoices.ListAsync(
            i => unpaid.Contains(i.PaymentStatus) && i.InvoiceType == InvoiceTypes.Standard && (customerId == null || i.ContactId == customerId),
            cancellationToken).ConfigureAwait(false);
        var byId = found
            .Where(i => IsIssued(i) && (currency is null || string.Equals(i.Currency, currency, StringComparison.Ordinal)) && (onlyInvoice ?? i.Id) == i.Id)
            .ToDictionary(i => i.Id);
        if (byId.Count == 0)
        {
            return [];
        }

        var ids = byId.Keys.ToList();
        var siblings = (await installments.ListAsync(i => ids.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Sequence)
            .ToLookup(i => i.InvoiceId);
        var taken = await allocations.ListAsync(a => a.Kind == PortfolioAllocationKinds.CoversReceivable && a.ReversedAt == null, cancellationToken).ConfigureAwait(false);
        var covered = taken.Select(a => a.InvoiceInstallmentId).ToHashSet();
        var held = await remitted.ListAsync(i => i.Status == CollectionItemStatuses.Pending || i.Status == CollectionItemStatuses.Presented, cancellationToken).ConfigureAwait(false);
        covered.UnionWith(held.Select(i => (Guid?)i.InstallmentId));
        bool Wanted(OpenInstallment row) =>
            row.OpenAmount > 0m && !covered.Contains(row.Installment.Id) && (installmentId ?? row.Installment.Id) == row.Installment.Id;
        bool InPeriod(OpenInstallment row) => !(row.Installment.DueDate < dueFrom) && !(row.Installment.DueDate > dueTo);

        return ids
            .SelectMany(id => Distribute(byId[id], siblings[id]))
            .Where(row => Wanted(row) && InPeriod(row))
            .OrderBy(row => row.Installment.DueDate)
            .ThenBy(row => row.Installment.Sequence)
            .Take(Limit)
            .ToList();
    }

    private static bool IsIssued(Invoice invoice) =>
        string.Equals(invoice.Status, InvoiceStatuses.Approved, StringComparison.Ordinal) || string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal);

    private static IEnumerable<OpenInstallment> Distribute(Invoice invoice, IEnumerable<InvoiceInstallment> schedule)
    {
        var paid = invoice.TotalPaid;
        foreach (var installment in schedule)
        {
            var applied = Math.Min(paid, installment.Amount);
            paid -= applied;
            yield return new OpenInstallment(installment, invoice, installment.Amount - applied);
        }
    }
}
