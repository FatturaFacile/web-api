// <copyright file="RecordReturnCreditNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="RecordReturnCreditNoteCommand"/> (Laravel "ProcurementService::recordReturnCreditNote"): the return must
/// wait for credit, and a linked document must be a credit note (TD04) of the supplier of the return. The reference defaults
/// to the number of the document. The credit is booked in the general ledger by <see cref="PurchaseReturnJournalPoster"/>; the audit ledger is not ported (see the README).
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="returns">The purchase returns.</param>
/// <param name="journal">The ledger entry of the credit note.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordReturnCreditNoteCommandHandler(
    PurchaseReturnReader reader,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseReturn> returns,
    IPurchaseReturnJournalPoster journal,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordReturnCreditNoteCommand, PurchaseReturnDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReturnDto> Handle(RecordReturnCreditNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReturnDto> HandleCoreAsync(RecordReturnCreditNoteCommand request, CancellationToken cancellationToken)
    {
        var purchaseReturn = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var reference = string.IsNullOrWhiteSpace(request.Input.CreditNoteReference) ? null : request.Input.CreditNoteReference.Trim();
        if (request.Input.PassiveInvoiceId is null && reference is null)
        {
            throw ProcurementErrors.RuleViolation("passive_invoice_id", "Give the credit note document or its reference.");
        }

        if (!purchaseReturn.AwaitsCreditNote)
        {
            throw ProcurementErrors.RuleViolation("status", $"A return in status {purchaseReturn.Status} is not waiting for a credit note.");
        }

        PassiveInvoice? document = null;
        if (request.Input.PassiveInvoiceId is { } documentId)
        {
            document = await invoices.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
            if (document?.IsCreditNote != true || document.SupplierId != purchaseReturn.SupplierId)
            {
                throw ProcurementErrors.RuleViolation("passive_invoice_id", "The document is not a credit note of the supplier of the return.");
            }
        }

        purchaseReturn.RecordCreditNote(document?.Id, reference ?? document?.InvoiceNumber);
        purchaseReturn.LinkJournalEntry(await journal.PostAsync(purchaseReturn, document, cancellationToken).ConfigureAwait(false));
        returns.Update(purchaseReturn);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(purchaseReturn, cancellationToken).ConfigureAwait(false);
    }
}
