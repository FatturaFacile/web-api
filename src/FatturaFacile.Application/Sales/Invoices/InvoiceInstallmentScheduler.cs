// <copyright file="InvoiceInstallmentScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The payment schedule ("scadenze") of an issued sales document (Laravel "InvoiceInstallmentService"). At issue the amount due is
/// split by the payment term of the document (its installments, percentages and days, end of month), in decimal arithmetic with
/// the last installment taking the rounding remainder; the due date of the document becomes the last installment. The open amount
/// of each installment is derived from what the document has been paid, applied to the earliest due dates first.
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="termInstallments">The payment term installment repository.</param>
/// <param name="installments">The invoice installment repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class InvoiceInstallmentScheduler(
    IRepository<PaymentTerm> terms,
    IRepository<PaymentTermInstallment> termInstallments,
    IRepository<InvoiceInstallment> installments,
    ITenantProvider tenants)
{
    private const int FullPercent = 100;

    /// <summary>
    /// Stores the installments of a document being issued; nothing is saved. Without a payment term the document keeps its single
    /// due date and no installment is stored; a credit note and a proforma have none.
    /// </summary>
    /// <param name="invoice">The invoice being issued, with its totals computed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the installments are tracked.</returns>
    public Task ScheduleAtIssueAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.PaymentTermId is { } termId && !invoice.IsCreditNote && !invoice.IsProforma
            ? ScheduleCoreAsync(invoice, termId, cancellationToken)
            : Task.CompletedTask;
    }

    /// <summary>
    /// Gets the installments of a document with what is paid and open on each, earliest first. A document without stored
    /// installments has one: its due date for its amount due.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment schedule.</returns>
    public Task<InvoiceInstallmentsDto> ScheduleOfAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return ScheduleOfCoreAsync(invoice, cancellationToken);
    }

    private static DateOnly DueDate(DateOnly date, int days, bool endOfMonth)
    {
        var due = date.AddDays(days);
        return endOfMonth ? new DateOnly(due.Year, due.Month, DateTime.DaysInMonth(due.Year, due.Month)) : due;
    }

    private async Task ScheduleCoreAsync(Invoice invoice, Guid termId, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(termId, cancellationToken).ConfigureAwait(false);
        var amount = DocumentTotalsCalculator.Round(invoice.AmountDue);
        if (term is null || amount <= 0m)
        {
            return;
        }

        var parts = (await termInstallments.ListAsync(p => p.PaymentTermId == termId, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.Sequence)
            .Select(p => (p.Sequence, p.Percent, p.Days))
            .ToList();
        if (parts.Count == 0)
        {
            parts.Add((1, FullPercent, term.Days));
        }

        var tenant = invoice.TenantId ?? tenants.TenantId;
        var allocated = 0m;
        DateOnly? last = null;
        for (var index = 0; index < parts.Count; index++)
        {
            var (sequence, percent, days) = parts[index];
            var share = index == parts.Count - 1
                ? DocumentTotalsCalculator.Round(amount - allocated)
                : DocumentTotalsCalculator.Round(amount * percent / FullPercent);
            allocated += share;
            if (share <= 0m)
            {
                continue;
            }

            last = DueDate(invoice.Date, days, term.EndOfMonth);
            var row = new InvoiceInstallment(invoice.Id, sequence, last.Value, share);
            row.AssignTenant(tenant);
            await installments.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        if (last is { } dueDate)
        {
            invoice.SetDueDate(dueDate);
        }
    }

    private async Task<InvoiceInstallmentsDto> ScheduleOfCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var stored = (await installments.ListAsync(i => i.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Sequence)
            .Select(i => (i.Sequence, (DateOnly?)i.DueDate, Amount: DocumentTotalsCalculator.Round(i.Amount)))
            .ToList();
        if (stored.Count == 0)
        {
            stored.Add((1, invoice.DueDate, DocumentTotalsCalculator.Round(invoice.AmountDue)));
        }

        var paid = invoice.TotalPaid;
        var rows = new List<InvoiceInstallmentDto>(stored.Count);
        foreach (var (sequence, dueDate, amount) in stored)
        {
            var applied = paid >= amount ? amount : Math.Max(paid, 0m);
            paid -= applied;
            rows.Add(new InvoiceInstallmentDto(sequence, dueDate, amount, DocumentTotalsCalculator.Round(applied), DocumentTotalsCalculator.Round(amount - applied)));
        }

        return new InvoiceInstallmentsDto(invoice.Id, invoice.Currency, rows);
    }
}
