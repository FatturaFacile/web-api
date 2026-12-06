// <copyright file="ApproveInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="ApproveInvoiceCommand"/>: only a draft can be approved; the approval is recorded on the timeline.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ApproveInvoiceCommandHandler(
    IRepository<Invoice> invoices,
    IDocumentEventRecorder events,
    InvoiceAssembler assembler,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : IRequestHandler<ApproveInvoiceCommand, InvoiceDto>
{
    /// <summary>
    /// The code of the business rule violation raised when the invoice is not a draft.
    /// </summary>
    public const string CannotBeApprovedCode = "invoice_cannot_be_approved";

    /// <inheritdoc />
    public Task<InvoiceDto> Handle(ApproveInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        if (!string.Equals(invoice.Status, InvoiceStatuses.Draft, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(
                CannotBeApprovedCode,
                $"Invoice in status [{invoice.Status}] cannot be approved.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = invoice.Status });
        }

        invoice.Approve();
        invoices.Update(invoice);
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            "approved",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_by"] = currentUser.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
