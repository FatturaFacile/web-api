// <copyright file="CommissionInvoices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Reads the invoices commissions and targets are computed on (Laravel "SalesCommissionService": issued invoices of a period,
/// their agent and their signed net amount). The agent is entered on the sales order, so an invoice takes it from there unless
/// it carries its own, and a credit note from the invoice it corrects.
/// </summary>
/// <param name="invoices">The invoices of the tenant.</param>
/// <param name="orders">The sales orders of the tenant.</param>
/// <param name="representatives">The sales representatives of the tenant.</param>
public sealed class CommissionInvoices(
    IRepository<Invoice> invoices,
    IRepository<SalesOrder> orders,
    IRepository<SalesRepresentative> representatives)
{
    /// <summary>
    /// The draft status. A draft carries a placeholder number until it is issued.
    /// </summary>
    private const string DraftStatus = "draft";

    /// <summary>
    /// The placeholder number of the drafts of the invoicing module.
    /// </summary>
    private const string DraftNumberPrefix = "DRAFT-";

    private static readonly string[] CountedTypes = [InvoiceTypes.Standard, InvoiceTypes.SdiElectronic, InvoiceTypes.ChQrBill, InvoiceTypes.CreditNote];

    private static readonly string[] VoidStatuses = ["cancelled", "void"];

    /// <summary>
    /// Gets the net amount of an invoice with its sign: a credit note is negative, even when it was stored positive.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The net amount, rounded to two decimals.</returns>
    public static decimal SignedNet(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var net = invoice.TotalNet;
        return Math.Round(invoice.IsCreditNote && net >= 0m ? -net : net, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Lists the invoices issued in a period: the counted types and the credit notes, not cancelled or void, and not a draft
    /// still holding its placeholder number.
    /// </summary>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="currency">Restricts the invoices to a currency, when given.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices.</returns>
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One predicate keeps the whole selection in the database query.")]
    public Task<IReadOnlyList<Invoice>> IssuedAsync(DateOnly from, DateOnly to, string? currency, CancellationToken cancellationToken)
    {
#pragma warning disable CA1310 // The predicate is translated to SQL, which has no culture-aware prefix comparison.
        Expression<Func<Invoice, bool>> issued = i =>
            i.Date >= from
            && i.Date <= to
            && CountedTypes.Contains(i.InvoiceType)
            && !VoidStatuses.Contains(i.Status)
            && (i.Status != DraftStatus || !i.InvoiceNumber.StartsWith(DraftNumberPrefix))
            && (currency == null || i.Currency == currency);
#pragma warning restore CA1310
        return invoices.ListAsync(issued, cancellationToken);
    }

    /// <summary>
    /// Resolves the agent of each invoice as a sales representative. "sales_rep_id" on an order is not constrained to a table,
    /// so it is read as a representative and then as the user of one.
    /// </summary>
    /// <param name="issued">The invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representative of each invoice that has one, by invoice identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Guid>> AgentsOfAsync(IReadOnlyList<Invoice> issued, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(issued);
        return ResolveAgentsAsync(issued, cancellationToken);
    }

    /// <summary>
    /// Sums the net sales of some representatives in a period and a currency: credit notes count against them.
    /// </summary>
    /// <param name="representativeIds">The representatives.</param>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="currency">The currency of the invoices to count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The net sales.</returns>
    public Task<decimal> NetSalesAsync(IReadOnlyCollection<Guid> representativeIds, DateOnly from, DateOnly to, string currency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(representativeIds);
        return SumNetSalesAsync(representativeIds, from, to, currency, cancellationToken);
    }

    private async Task<decimal> SumNetSalesAsync(IReadOnlyCollection<Guid> representativeIds, DateOnly from, DateOnly to, string currency, CancellationToken cancellationToken)
    {
        var issued = await IssuedAsync(from, to, currency, cancellationToken).ConfigureAwait(false);
        var agents = await ResolveAgentsAsync(issued, cancellationToken).ConfigureAwait(false);
        return issued
            .Where(i => agents.TryGetValue(i.Id, out var agent) && representativeIds.Contains(agent))
            .Sum(SignedNet);
    }

    private async Task<IReadOnlyDictionary<Guid, Guid>> ResolveAgentsAsync(IReadOnlyList<Invoice> issued, CancellationToken cancellationToken)
    {
        var originalIds = issued.Where(i => i.RelatedInvoiceId is not null).Select(i => i.RelatedInvoiceId).Distinct().ToList();
        var originals = (await invoices.ListAsync(i => originalIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var orderIds = issued.Select(i => i.SalesOrderId).Concat(originals.Values.Select(i => i.SalesOrderId)).Where(id => id is not null).Distinct().ToList();
        var orderAgents = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.SalesRepId);
        var all = await representatives.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var ids = all.Select(r => r.Id).ToHashSet();
        var byUser = new Dictionary<Guid, Guid>();
        foreach (var representative in all.Where(r => r.UserId is not null))
        {
            byUser[representative.UserId!.Value] = representative.Id;
        }

        Guid? Declared(Invoice invoice) =>
            invoice.SalesRepId ?? (invoice.SalesOrderId is { } orderId && orderAgents.TryGetValue(orderId, out var agent) ? agent : null);

        var agents = new Dictionary<Guid, Guid>();
        foreach (var invoice in issued)
        {
            var original = invoice.RelatedInvoiceId is { } relatedId && originals.TryGetValue(relatedId, out var found) ? found : null;
            var declared = Declared(invoice) ?? (original is null ? null : Declared(original));
            if (declared is not { } candidate)
            {
                continue;
            }

            if (ids.Contains(candidate))
            {
                agents[invoice.Id] = candidate;
            }
            else if (byUser.TryGetValue(candidate, out var representativeId))
            {
                agents[invoice.Id] = representativeId;
            }
        }

        return agents;
    }
}
