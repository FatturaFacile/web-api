// <copyright file="InvoiceCollections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Reads what happened to an invoice after its issue: the credit notes that correct it and the money received on it.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments.</param>
/// <param name="lines">The bank statement lines.</param>
public sealed class InvoiceCollections(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<BankStatementLine> lines)
{
    /// <summary>Gets the gross amount of the issued credit notes that correct an invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absolute gross totals of the credit notes, rounded to cents.</returns>
    public Task<decimal> CreditedGrossAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return CreditedGrossCoreAsync(invoice.Id, cancellationToken);
    }

    /// <summary>Gets the money received on an invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="reconciledOnly">Whether to count only the payments whose bank statement line is reconciled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The received amount, rounded to cents.</returns>
    public async Task<decimal> PaidAsync(Guid invoiceId, bool reconciledOnly, CancellationToken cancellationToken)
    {
        var received = await payments.ListAsync(p => p.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        if (reconciledOnly)
        {
            var lineIds = received.Select(p => p.BankStatementLineId).OfType<Guid>().Distinct().ToList();
            var reconciled = lineIds.Count == 0
                ? []
                : (await lines.ListAsync(l => lineIds.Contains(l.Id) && l.Reconciled, cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
            received = [.. received.Where(p => p.BankStatementLineId is { } line && reconciled.Contains(line))];
        }

        return CommissionMath.Round(CommissionMath.Round(received.Sum(p => p.Amount), 4));
    }

    private async Task<decimal> CreditedGrossCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var notes = await invoices
            .ListAsync(i => i.RelatedInvoiceId == invoiceId && i.InvoiceType == InvoiceTypes.CreditNote, cancellationToken)
            .ConfigureAwait(false);
        return CommissionMath.Round(notes
            .Where(note => !CommissionInvoiceRules.IsVoid(note) && CommissionInvoiceRules.IsIssued(note))
            .Sum(note => Math.Abs(note.TotalGross)));
    }
}
