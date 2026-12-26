// <copyright file="ForecastingLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Reads the ledgers of the other modules that feed the liquidity forecast.</summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="payments">The customer payments.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
/// <param name="contacts">The contacts.</param>
public sealed class ForecastingLedgerReader(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<PassiveInvoice> supplierInvoices,
    IRepository<Contact> contacts)
{
    /// <summary>Reads the issued receivables not collected in full that have a due date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receivables of every currency.</returns>
    public async Task<IReadOnlyList<OpenReceivable>> OpenReceivablesAsync(CancellationToken cancellationToken)
    {
        var rows = await invoices.ListAsync(i => i.PaymentStatus != InvoiceStatuses.Paid && i.DueDate != null, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(i => OpenItemFilters.IsCollectable(i) && i.OutstandingAmount > 0m)
            .Select(i => new OpenReceivable(i.Id, i.ContactId, i.InvoiceNumber, i.DueDate!.Value, i.OutstandingAmount, i.Currency)).ToList();
    }

    /// <summary>Reads the receivables paid in full since a day.</summary>
    /// <param name="since">The first day of the last payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settled receivables.</returns>
    public async Task<IReadOnlyList<SettledInvoice>> SettledSinceAsync(DateOnly since, CancellationToken cancellationToken)
    {
        var recent = await payments.ListAsync(p => p.Type == InvoicePayment.TypePayment && p.PaidAt >= since, cancellationToken).ConfigureAwait(false);
        var settled = recent.GroupBy(p => p.InvoiceId).ToDictionary(g => g.Key, g => g.Max(p => p.PaidAt));
        if (settled.Count == 0)
        {
            return [];
        }

        var ids = settled.Keys.ToArray();
        var rows = await invoices.ListAsync(i => ids.Contains(i.Id) && i.PaymentStatus == InvoiceStatuses.Paid && i.DueDate != null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(OpenItemFilters.IsCollectable).Select(i => new SettledInvoice(i.ContactId, i.DueDate!.Value, settled[i.Id]))];
    }

    /// <summary>Reads the open supplier bills of a currency, as certain payments on their due date.</summary>
    /// <param name="currency">The currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    public async Task<IReadOnlyList<ProjectionPayment>> OpenPayablesAsync(string currency, CancellationToken cancellationToken)
    {
        var rows = await supplierInvoices.ListAsync(i => i.Currency == currency && i.PaymentStatus != PassiveInvoiceStatuses.Paid, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(i => !OpenItemFilters.IsCreditNote(i) && i.OpenAmount > 0m)
            .Select(i => new ProjectionPayment(i.OpenAmount, i.DueDate ?? i.Date)).ToList();
    }

    /// <summary>Reads the names of customers.</summary>
    /// <param name="ids">The customers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by customer.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> CustomerNamesAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToArray();
        if (wanted.Length == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var rows = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id, c => c.DisplayName);
    }

    /// <summary>Reads the numbers of invoices.</summary>
    /// <param name="ids">The invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The numbers by invoice.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> InvoiceNumbersAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToArray();
        if (wanted.Length == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var rows = await invoices.ListAsync(i => wanted.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(i => i.Id, i => i.InvoiceNumber);
    }
}
