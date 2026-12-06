// <copyright file="ReceivablesAgingReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Builds the receivables aging report by installment (Laravel "SalesReportService::receivablesAging"): the open installments
/// of the posted invoices, unpaid or partially paid, grouped by customer and currency; credit notes, proformas and
/// self-invoices are left out.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="scheduler">The installment scheduler.</param>
public sealed class ReceivablesAgingReportBuilder(
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    InvoiceInstallmentScheduler scheduler)
{
    /// <summary>
    /// Builds the report.
    /// </summary>
    /// <param name="asOf">The report date.</param>
    /// <param name="customerId">Restricts the report to a customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<ReceivablesAgingReportDto> BuildAsync(DateOnly asOf, Guid? customerId, CancellationToken cancellationToken)
    {
        const string posted = InvoiceStatuses.Posted;
        var documents = (await invoices.ListAsync(
                i => i.Status == posted && i.Date <= asOf && (customerId == null || i.ContactId == customerId),
                cancellationToken).ConfigureAwait(false))
            .Where(IsOpenReceivable)
            .OrderBy(i => i.Date)
            .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
            .ToList();
        List<AgingReportRow> rows = [];
        foreach (var invoice in documents)
        {
            var schedule = await scheduler.ScheduleOfAsync(invoice, cancellationToken).ConfigureAwait(false);
            rows.AddRange(schedule.Installments.Where(i => i.Open > 0m).Select(i => ToRow(invoice, i, asOf)));
        }

        var ids = rows.Select(r => r.Invoice.ContactId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var customers = rows
            .GroupBy(r => (r.Invoice.ContactId, r.Invoice.Currency))
            .Select(g => ToCustomer(g.Key.ContactId, names.GetValueOrDefault(g.Key.ContactId), g.Key.Currency, [.. g]))
            .OrderByDescending(c => c.TotalOpen);
        var totals = rows
            .GroupBy(r => r.Invoice.Currency, StringComparer.Ordinal)
            .Select(g => ToTotal(g.Key, [.. g]));
        return new ReceivablesAgingReportDto(asOf, [.. customers], [.. totals]);
    }

    private static bool IsOpenReceivable(Invoice invoice) => IsReceivableType(invoice) && IsUnsettled(invoice);

    private static bool IsReceivableType(Invoice invoice) => !invoice.IsProforma && !invoice.IsCreditNote && !invoice.IsSelfInvoice;

    private static bool IsUnsettled(Invoice invoice) =>
        string.Equals(invoice.PaymentStatus, InvoiceStatuses.Unpaid, StringComparison.Ordinal)
        || string.Equals(invoice.PaymentStatus, InvoiceStatuses.PartiallyPaid, StringComparison.Ordinal);

    private static AgingReportRow ToRow(Invoice invoice, InvoiceInstallmentDto installment, DateOnly asOf)
    {
        var days = installment.DueDate is { } due ? Math.Max(0, asOf.DayNumber - due.DayNumber) : 0;
        return new AgingReportRow(invoice, installment.Sequence, installment.DueDate, ReceivablesMath.Round(installment.Open), days, AgingReportBucket.Of(days));
    }

    private static decimal Sum(IEnumerable<AgingReportRow> rows, string bucket) =>
        ReceivablesMath.Round(rows.Where(r => string.Equals(r.Bucket, bucket, StringComparison.Ordinal)).Sum(r => r.Open));

    private static AgingReportCustomerDto ToCustomer(Guid customerId, string? name, string currency, List<AgingReportRow> rows) =>
        new(
            customerId,
            name,
            currency,
            Sum(rows, AgingReportBucket.Current),
            Sum(rows, AgingReportBucket.Days1To30),
            Sum(rows, AgingReportBucket.Days31To60),
            Sum(rows, AgingReportBucket.Days61To90),
            Sum(rows, AgingReportBucket.Over90),
            ReceivablesMath.Round(rows.Sum(r => r.Open)),
            [.. rows.Select(r => new AgingReportDocumentDto(r.Invoice.Id, r.Invoice.InvoiceNumber, r.Sequence, r.DueDate, r.Open, r.DaysPastDue, r.Bucket))]);

    private static AgingReportTotalDto ToTotal(string currency, List<AgingReportRow> rows) =>
        new(
            currency,
            Sum(rows, AgingReportBucket.Current),
            Sum(rows, AgingReportBucket.Days1To30),
            Sum(rows, AgingReportBucket.Days31To60),
            Sum(rows, AgingReportBucket.Days61To90),
            Sum(rows, AgingReportBucket.Over90),
            ReceivablesMath.Round(rows.Sum(r => r.Open)));
}
