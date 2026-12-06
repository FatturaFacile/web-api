// <copyright file="IssueDebitNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Handles <see cref="IssueDebitNoteCommand"/>.
/// </summary>
/// <param name="issuer">The corrective note issuer.</param>
/// <param name="assembler">The invoice assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueDebitNoteCommandHandler(CorrectiveNoteIssuer issuer, InvoiceAssembler assembler, IUnitOfWork unitOfWork)
    : IRequestHandler<IssueDebitNoteCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(IssueDebitNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(IssueDebitNoteCommand command, CancellationToken cancellationToken)
    {
        var note = await issuer.IssueAsync(
            new CorrectiveNoteRequest(
                command.OriginalInvoiceId.Value!.Value,
                CorrectiveNoteKind.Debit,
                command.Date.Value,
                command.DueDate.Value,
                command.Notes.Value,
                command.Items.Value!),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(note, cancellationToken).ConfigureAwait(false);
    }
}
