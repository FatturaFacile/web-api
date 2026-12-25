// <copyright file="DssSalesReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the sales side: posted invoices and quotes.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="payments">The invoice payments.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="scope">The company scope of the user.</param>
/// <param name="executor">The query executor.</param>
public sealed class DssSalesReader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<InvoicePayment> payments,
    IRepository<JournalEntry> entries,
    IRepository<Quote> quotes,
    ICompanyBranchProvider scope,
    IQueryExecutor executor)
{
    private static readonly string[] WonStatuses = [QuoteStatus.Accepted, QuoteStatus.Invoiced];

    /// <summary>Reads the posted invoices of a range.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    internal async Task<DssCommercial> ReadAsync(DssWorkspace workspace, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = (await invoices.ListAsync(i => i.PostedAt != null && i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false)).ToList();
        var companies = await CompaniesAsync(rows, cancellationToken).ConfigureAwait(false);

        // An invoice whose journal entry the user cannot see belongs to a company out of scope.
        if (scope.ActiveCompanyId is not null || scope.AllowedCompanyIds is not null)
        {
            _ = rows.RemoveAll(i => i.JournalEntryId is { } entry && !companies.ContainsKey(entry));
        }

        var selected = rows
            .Select(i => (Invoice: i, Entity: i.JournalEntryId is { } entry && companies.GetValueOrDefault(entry) is { } company ? company : workspace.Directory.TenantId))
            .Where(p => workspace.Filter.IncludesEntity(p.Entity))
            .ToList();
        var ids = selected.ConvertAll(p => p.Invoice.Id);
        var paid = (await payments.ListAsync(p => ids.Contains(p.InvoiceId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Max(p => p.PaidAt));
        var lines = await items.ListAsync(l => ids.Contains(l.InvoiceId), cancellationToken).ConfigureAwait(false);
        var sales = selected.ConvertAll(p => ToSale(workspace, p.Invoice, p.Entity, paid));
        var byId = selected.ToDictionary(p => p.Invoice.Id, p => p.Invoice);
        var nets = sales.ToDictionary(s => s.InvoiceId, s => s.Net);

        return new DssCommercial(
            sales,
            [
                .. lines.Select(l =>
                {
                    var invoice = byId[l.InvoiceId];
                    var sign = IsCreditNote(invoice) ? -1 : 1;
                    var amount = invoice.TotalNet == 0m ? 0m : Math.Round(l.LineTotal / invoice.TotalNet * nets[l.InvoiceId], 4, MidpointRounding.AwayFromZero);
                    return new DssSaleLine(l.ProductId, sign * l.Quantity, amount);
                }),
            ]);
    }

    /// <summary>The share of the quotes of a range that were won, superseded revisions and drafts excluded.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The percentage, or <see langword="null"/> without quotes.</returns>
    internal async Task<decimal?> WinRateAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var sent = quotes.Query().Where(q => q.Status != QuoteStatus.Draft && q.IsCurrentRevision && q.Date >= from && q.Date <= to);
        var total = await executor.CountAsync(sent, cancellationToken).ConfigureAwait(false);
        if (total == 0)
        {
            return null;
        }

        var won = await executor.CountAsync(sent.Where(q => WonStatuses.Contains(q.Status) || q.ConvertedToOrderId != null), cancellationToken).ConfigureAwait(false);
        return Math.Round(won * 100m / total, 2, MidpointRounding.AwayFromZero);
    }

    private static bool IsCreditNote(Invoice invoice) => string.Equals(invoice.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal);

    private static DssSale ToSale(DssWorkspace workspace, Invoice invoice, Guid legalEntity, Dictionary<Guid, DateOnly> paid)
    {
        var sign = IsCreditNote(invoice) ? -1 : 1;
        var isPaid = string.Equals(invoice.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal);
        var channel = invoice switch
        {
            { ProjectId: not null } => "project",
            { SalesOrderId: not null } => "order",
            _ => "direct",
        };

        return new DssSale
        {
            InvoiceId = invoice.Id,
            LegalEntityId = legalEntity,
            CounterpartyId = invoice.ContactId,
            Channel = channel,
            Date = invoice.Date,
            DueDate = invoice.DueDate,
            PaidDate = isPaid ? PaidDate(invoice, paid) : null,
            IsOpen = !isPaid && sign > 0 && invoice.TotalGross > invoice.TotalPaid,
            Net = workspace.Convert(sign * invoice.TotalNet, invoice.Currency, invoice.Date),
            Discount = workspace.Convert(sign * invoice.DiscountAmount, invoice.Currency, invoice.Date),
        };
    }

    private static DateOnly PaidDate(Invoice invoice, Dictionary<Guid, DateOnly> paid) =>
        paid.TryGetValue(invoice.Id, out var day) ? day : DateOnly.FromDateTime(invoice.UpdatedAt ?? invoice.PostedAt ?? invoice.Date.ToDateTime(TimeOnly.MinValue));

    private async Task<Dictionary<Guid, Guid?>> CompaniesAsync(List<Invoice> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Where(i => i.JournalEntryId != null).Select(i => i.JournalEntryId!.Value).Distinct().ToList();
        var query = entries.Query().Where(e => ids.Contains(e.Id)).Select(e => new { e.Id, e.CompanyId });
        var found = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(e => e.Id, e => e.CompanyId);
    }
}
