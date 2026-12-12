// <copyright file="PaymentProposalPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Chooses the supplier invoices a payment proposal covers (Laravel "PaymentProposalService::candidates" and "selection"): the open
/// invoices in the currency of the bank account that fall due by the end of the period, or whose early payment discount is still open
/// on the execution day, leaving out the credit notes, the invoices blocked from payment, the invoices on another proposal that is waiting or approved and
/// the suppliers that have no IBAN.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="contacts">The suppliers.</param>
/// <param name="paymentTerms">The payment terms.</param>
public sealed class PaymentProposalPlanner(
    IRepository<PassiveInvoice> invoices,
    IRepository<PaymentProposal> proposals,
    IRepository<PaymentProposalLine> proposalLines,
    IRepository<Contact> contacts,
    IRepository<PaymentTerm> paymentTerms)
{
    /// <summary>The index of the creditor IBAN in the lines of a Swiss QR bill payload.</summary>
    private const int QrIbanLine = 3;

    /// <summary>The index of the creditor reference in the lines of a Swiss QR bill payload.</summary>
    private const int QrReferenceLine = 28;

    /// <summary>
    /// Gets the IBAN to pay an invoice on: the IBAN of its QR bill, or else the IBAN (or QR-IBAN) of the supplier.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="supplier">The supplier.</param>
    /// <returns>The IBAN without spaces, or <see langword="null"/> when none is known.</returns>
    public static string? IbanOf(PassiveInvoice invoice, Contact? supplier)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var iban = QrIban(invoice);
        if (string.IsNullOrEmpty(iban))
        {
            iban = supplier?.Iban;
        }

        if (string.IsNullOrEmpty(iban))
        {
            iban = supplier?.QrIban;
        }

        return string.IsNullOrEmpty(iban) ? null : iban.Replace(" ", string.Empty, StringComparison.Ordinal);
    }

    /// <summary>
    /// Gets the structured creditor reference of the QR bill of an invoice, if it has one.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The reference, or <see langword="null"/> when the invoice has no QR bill or the bill has no reference.</returns>
    public static string? StructuredReferenceOf(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        if (invoice.QrRawPayload is not { } payload)
        {
            return null;
        }

        var lines = payload.Trim().Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
        return lines.Length > QrReferenceLine && lines[QrReferenceLine].Length > 0 ? lines[QrReferenceLine] : null;
    }

    /// <summary>
    /// Plans a proposal.
    /// </summary>
    /// <param name="currency">The currency of the bank account.</param>
    /// <param name="executionDate">The day the bank executes the payments.</param>
    /// <param name="dueUntil">The last due date the proposal covers.</param>
    /// <param name="withDiscounts">Whether the invoices with an open early payment discount are proposed.</param>
    /// <param name="supplierIds">The suppliers to keep, or <see langword="null"/> or empty for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoices to pay and the ones left out.</returns>
    public Task<ProposalPlan> PlanAsync(string currency, DateOnly executionDate, DateOnly dueUntil, bool withDiscounts, IReadOnlyList<Guid>? supplierIds, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        return PlanCoreAsync(currency, executionDate, dueUntil, withDiscounts, supplierIds, cancellationToken);
    }

    private static string? QrIban(PassiveInvoice invoice)
    {
        if (invoice.QrRawPayload is not { } payload)
        {
            return null;
        }

        var lines = payload.Trim().Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
        return lines.Length > QrIbanLine ? lines[QrIbanLine] : null;
    }

    private static PlannedProposalLine? Select(PassiveInvoice invoice, DateOnly executionDate, DateOnly dueUntil, PaymentTerm? term)
    {
        var open = invoice.OpenAmount;
        if (open <= 0m)
        {
            return null;
        }

        var due = new PlannedProposalLine(invoice.Id, invoice.SupplierId, PaymentProposalReasons.Due, invoice.DueDate, DiscountDeadline: null, open, 0m, open);
        if (term is { DiscountPercent: > 0m, DiscountDays: > 0 } && invoice.TotalPaid == 0m)
        {
            var deadline = invoice.Date.AddDays(term.DiscountDays.Value);
            if (executionDate <= deadline)
            {
                var discount = Math.Round(open * term.DiscountPercent.Value / 100m, 2, MidpointRounding.AwayFromZero);
                return due with { Reason = PaymentProposalReasons.Discount, DiscountDeadline = deadline, DiscountAmount = discount, Amount = open - discount };
            }
        }

        return invoice.DueDate is { } dueDate && dueDate <= dueUntil ? due : null;
    }

    private async Task<ProposalPlan> PlanCoreAsync(string currency, DateOnly executionDate, DateOnly dueUntil, bool withDiscounts, IReadOnlyList<Guid>? supplierIds, CancellationToken cancellationToken)
    {
        var drafts = await proposals.ListAsync(p => p.Status != PaymentProposalStatuses.Rejected, cancellationToken).ConfigureAwait(false);
        var draftIds = drafts.Select(p => p.Id).ToList();
        var busy = (await proposalLines.ListAsync(l => draftIds.Contains(l.PaymentProposalId), cancellationToken).ConfigureAwait(false))
            .Select(l => l.PassiveInvoiceId)
            .ToHashSet();
        HashSet<Guid> keep = [.. supplierIds ?? []];
        var candidates = (await invoices.ListAsync(
                i => i.Currency == currency
                    && i.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType
                    && i.PaymentStatus != PassiveInvoiceStatuses.Paid,
                cancellationToken).ConfigureAwait(false))
            .Where(i => !i.IsPaymentBlocked && !busy.Contains(i.Id) && (keep.Count == 0 || keep.Contains(i.SupplierId)))
            .OrderBy(i => i.DueDate)
            .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
            .ToList();
        var supplierKeys = candidates.Select(i => i.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierKeys.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var termKeys = suppliers.Values.Where(c => c.PaymentTermId is not null).Select(c => c.PaymentTermId!.Value).Distinct().ToList();
        var terms = (await paymentTerms.ListAsync(t => termKeys.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var selected = new List<PlannedProposalLine>();
        var excluded = new List<PaymentProposalExclusionDto>();
        foreach (var invoice in candidates)
        {
            _ = suppliers.TryGetValue(invoice.SupplierId, out var supplier);
            PaymentTerm? term = null;
            if (withDiscounts && supplier?.PaymentTermId is { } termId)
            {
                _ = terms.TryGetValue(termId, out term);
            }

            if (Select(invoice, executionDate, dueUntil, term) is not { } line)
            {
                continue;
            }

            if (IbanOf(invoice, supplier) is null)
            {
                excluded.Add(new PaymentProposalExclusionDto(invoice.Id, invoice.InvoiceNumber, "supplier_without_iban"));
                continue;
            }

            selected.Add(line);
        }

        return new ProposalPlan(selected, excluded);
    }
}
