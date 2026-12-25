// <copyright file="DueCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Lists what falls due between two dates, receivables and payables.</summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="passive">The supplier invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class DueCalendarQueryHandler(IRepository<Invoice> invoices, IRepository<PassiveInvoice> passive, KpiContext context)
    : IRequestHandler<DueCalendarQuery, DueCalendarDto>
{
    /// <inheritdoc/>
    public Task<DueCalendarDto> Handle(DueCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsOpen(Invoice invoice) => !invoice.IsProforma && !invoice.IsCreditNote && invoice.OutstandingAmount > 0m;

    private async Task<DueCalendarDto> HandleCoreAsync(DueCalendarQuery request, CancellationToken cancellationToken)
    {
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = ReportPeriod.Parse(request.From) ?? ReportPeriod.StartOfMonth(today);
        var to = ReportPeriod.Parse(request.To) ?? ReportPeriod.EndOfMonth(from);
        if (to.DayNumber - from.DayNumber > ReportPeriod.MaxDays)
        {
            throw AnalyticsErrors.CalendarRangeTooLong();
        }

        var documents = new List<(DueCalendarEntryDto Entry, decimal Amount)>();
        if (!string.Equals(request.Direction, DueCalendarDirections.Out, StringComparison.Ordinal))
        {
            documents.AddRange(await ReceivablesAsync(from, to, today, request.ContactId, cancellationToken).ConfigureAwait(false));
        }

        if (!string.Equals(request.Direction, DueCalendarDirections.In, StringComparison.Ordinal))
        {
            documents.AddRange(await PayablesAsync(from, to, today, request.ContactId, cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(request.OverdueOnly, "1", StringComparison.Ordinal) || string.Equals(request.OverdueOnly, "true", StringComparison.Ordinal))
        {
            _ = documents.RemoveAll(d => !d.Entry.IsOverdue);
        }

        var contacts = await context.ContactsAsync(documents.Select(d => d.Entry.ContactId), cancellationToken).ConfigureAwait(false);
        var collect = documents.Where(d => string.Equals(d.Entry.Direction, DueCalendarDirections.In, StringComparison.Ordinal)).Sum(d => d.Amount);
        var pay = documents.Where(d => string.Equals(d.Entry.Direction, DueCalendarDirections.Out, StringComparison.Ordinal)).Sum(d => d.Amount);
        return new DueCalendarDto(
            from,
            to,
            [
                .. documents
                    .Select(d => d.Entry with { ContactName = contacts.GetValueOrDefault(d.Entry.ContactId)?.DisplayName })
                    .OrderBy(e => e.DueDate)
                    .ThenBy(e => e.DocumentNumber, StringComparer.Ordinal),
            ],
            new DueCalendarTotalsDto(KpiAmounts.Text(collect), KpiAmounts.Text(pay), KpiAmounts.Text(collect - pay)));
    }

    private async Task<IEnumerable<(DueCalendarEntryDto Entry, decimal Amount)>> ReceivablesAsync(
        DateOnly from,
        DateOnly to,
        DateOnly today,
        Guid? contactId,
        CancellationToken cancellationToken)
    {
        var found = await invoices.ListAsync(
            i => i.DueDate >= from && i.DueDate <= to && i.PaymentStatus != InvoiceStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        return found
            .Where(i => IsOpen(i) && (contactId is null || i.ContactId == contactId))
            .Select(i => (
                new DueCalendarEntryDto(
                    DueCalendarDirections.In,
                    i.Id,
                    i.InvoiceNumber,
                    i.ContactId,
                    ContactName: null,
                    i.DueDate!.Value,
                    KpiAmounts.Text(i.OutstandingAmount),
                    i.Currency,
                    i.PaymentStatus,
                    i.DueDate < today),
                i.OutstandingAmount));
    }

    private async Task<IEnumerable<(DueCalendarEntryDto Entry, decimal Amount)>> PayablesAsync(
        DateOnly from,
        DateOnly to,
        DateOnly today,
        Guid? contactId,
        CancellationToken cancellationToken)
    {
        var found = await passive.ListAsync(
            i => i.DueDate >= from && i.DueDate <= to
                && i.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType
                && i.PaymentStatus != PassiveInvoiceStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        return found
            .Where(i => (contactId is null || i.SupplierId == contactId) && i.OpenAmount > 0m)
            .Select(i => (
                new DueCalendarEntryDto(
                    DueCalendarDirections.Out,
                    i.Id,
                    i.InvoiceNumber,
                    i.SupplierId,
                    ContactName: null,
                    i.DueDate!.Value,
                    KpiAmounts.Text(i.OpenAmount),
                    i.Currency,
                    i.PaymentStatus,
                    i.DueDate < today),
                i.OpenAmount));
    }
}
