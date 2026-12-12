// <copyright file="ListPaymentFlowPayablesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.PaymentProposals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>
/// Handles <see cref="ListPaymentFlowPayablesQuery"/> (Laravel "PaymentProposalService::openPayables"): invoices held by another active
/// batch or proposal, blocked invoices and credit notes are left out.
/// </summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="proposals">The payment proposals.</param>
/// <param name="proposalLines">The invoices of the proposals.</param>
/// <param name="lines">The stored payments.</param>
/// <param name="batches">The batches.</param>
/// <param name="contacts">The suppliers.</param>
public sealed class ListPaymentFlowPayablesQueryHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<PaymentProposal> proposals,
    IRepository<PaymentProposalLine> proposalLines,
    IRepository<PaymentLine> lines,
    IRepository<PaymentBatch> batches,
    IRepository<Contact> contacts)
    : IRequestHandler<ListPaymentFlowPayablesQuery, IReadOnlyList<PaymentFlowPayableDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PaymentFlowPayableDto>> Handle(ListPaymentFlowPayablesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PaymentFlowPayableDto>> HandleCoreAsync(ListPaymentFlowPayablesQuery query, CancellationToken cancellationToken)
    {
        var currency = string.IsNullOrWhiteSpace(query.Currency) ? "EUR" : query.Currency.ToUpperInvariant();
        var open = (await invoices.ListAsync(
                i => i.Currency == currency
                    && i.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType
                    && i.PaymentStatus != PassiveInvoiceStatuses.Paid,
                cancellationToken).ConfigureAwait(false))
            .Where(i => !i.IsPaymentBlocked && i.OpenAmount > 0m)
            .ToList();
        var drafts = (await proposals.ListAsync(p => p.Status != PaymentProposalStatuses.Rejected, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
        var busy = (await proposalLines.ListAsync(l => drafts.Contains(l.PaymentProposalId), cancellationToken).ConfigureAwait(false))
            .Select(l => l.PassiveInvoiceId)
            .ToHashSet();
        var held = await PaymentHoldReader.ReadAsync(lines, batches, [.. open.Select(i => i.Id)], [], cancellationToken).ConfigureAwait(false);
        busy.UnionWith(held.Where(h => h.Line.InvoiceId is not null).Select(h => h.Line.InvoiceId!.Value));
        var available = open.Where(i => !busy.Contains(i.Id))
            .OrderBy(i => i.DueDate)
            .ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal)
            .ToList();
        var supplierIds = available.Select(i => i.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var rows = available.Select(i =>
        {
            _ = suppliers.TryGetValue(i.SupplierId, out var supplier);
            return new PaymentFlowPayableDto(i.Id, i.InvoiceNumber, i.SupplierId, supplier?.DisplayName ?? string.Empty, i.DueDate, i.OpenAmount, i.Currency, PaymentProposalPlanner.IbanOf(i, supplier));
        });
        return [.. rows];
    }
}
