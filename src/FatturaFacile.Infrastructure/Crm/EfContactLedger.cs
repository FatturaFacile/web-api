// <copyright file="EfContactLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// The <see cref="IContactLedger"/> read from the issued invoices, the credit notes and the payments of the active tenant
/// (Laravel "ContactInsights"): the totals of the contact overview and statistics, and the account statement lines.
/// Amounts are aggregated in memory so the figures are identical on SQLite and PostgreSQL.
/// </summary>
/// <param name="context">The database context (the tenant and soft-delete filters apply).</param>
/// <param name="clock">The clock.</param>
public sealed class EfContactLedger(ApplicationDbContext context, IDateTimeProvider clock) : IContactLedger
{
    /// <inheritdoc/>
    public Task<ContactFinancialTotals> GetTotalsAsync(IReadOnlyCollection<Guid> contactIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contactIds);
        return contactIds.Count == 0 ? Task.FromResult(ContactFinancialTotals.Empty) : TotalsCoreAsync(contactIds, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ContactStatementLine>> GetStatementAsync(Guid contactId, DateTime asOf, CancellationToken cancellationToken)
    {
        var last = DateOnly.FromDateTime(asOf);
        var invoices = (await IssuedAsync([contactId], cancellationToken).ConfigureAwait(false)).Where(i => i.Date <= last).ToList();
        var ids = invoices.Where(i => !IsCreditNote(i)).Select(i => i.Id).ToList();
        var payments = await context.InvoicePayments.AsNoTracking()
            .Where(p => ids.Contains(p.InvoiceId) && p.Type == InvoicePayment.TypePayment && p.PaidAt <= last)
            .Select(p => new Movement(p.PaidAt, "payment", p.Reference ?? string.Empty, 0m, p.Amount))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return Statement(invoices, payments);
    }

    private static List<ContactStatementLine> Statement(List<IssuedInvoice> invoices, List<Movement> payments)
    {
        var movements = invoices
            .Select(i => IsCreditNote(i)
                ? new Movement(i.Date, "credit_note", i.Number, 0m, i.Gross)
                : new Movement(i.Date, "invoice", i.Number, i.Gross, 0m))
            .Concat(payments)
            .OrderBy(m => m.Date)
            .ThenBy(m => m.Type, StringComparer.Ordinal)
            .ThenBy(m => m.Reference, StringComparer.Ordinal)
            .ToList();
        var balance = 0m;
        var lines = new List<ContactStatementLine>(movements.Count);
        foreach (var movement in movements)
        {
            balance += movement.Debit - movement.Credit;
            lines.Add(new ContactStatementLine(movement.Date.ToDateTime(TimeOnly.MinValue), movement.Type, movement.Reference, movement.Debit, movement.Credit, balance));
        }

        return lines;
    }

    private static bool IsCreditNote(IssuedInvoice invoice) => string.Equals(invoice.Type, InvoiceTypes.CreditNote, StringComparison.Ordinal);

    private static decimal Open(IssuedInvoice invoice) => Math.Max(0m, invoice.Receivable - invoice.Paid);

    private async Task<ContactFinancialTotals> TotalsCoreAsync(IReadOnlyCollection<Guid> contactIds, CancellationToken cancellationToken)
    {
        var invoices = await IssuedAsync(contactIds, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var billable = invoices.Where(i => !IsCreditNote(i)).ToList();
        var credited = invoices.Where(IsCreditNote).Sum(i => i.Gross);
        var outstanding = billable.Sum(Open);
        var overdue = billable.Where(i => i.DueDate is { } due && due < today).Sum(Open);
        return new ContactFinancialTotals(
            billable.Count,
            billable.Sum(i => i.Gross) - credited,
            billable.Sum(i => i.Paid),
            outstanding,
            overdue,
            billable.Count == 0 ? null : billable.Max(i => i.Date).ToDateTime(TimeOnly.MinValue));
    }

    private Task<List<IssuedInvoice>> IssuedAsync(IReadOnlyCollection<Guid> contactIds, CancellationToken cancellationToken)
    {
        return context.Invoices.AsNoTracking()
            .Where(i => contactIds.Contains(i.ContactId) && i.Status == InvoiceStatuses.Posted && i.InvoiceType != InvoiceTypes.Proforma)
            .Select(i => new IssuedInvoice(i.Id, i.InvoiceType, i.InvoiceNumber, i.Date, i.DueDate, i.TotalGross, i.ReceivableAmount, i.TotalPaid))
            .ToListAsync(cancellationToken);
    }

    private sealed record IssuedInvoice(Guid Id, string Type, string Number, DateOnly Date, DateOnly? DueDate, decimal Gross, decimal Receivable, decimal Paid);

    private sealed record Movement(DateOnly Date, string Type, string Reference, decimal Debit, decimal Credit);
}
