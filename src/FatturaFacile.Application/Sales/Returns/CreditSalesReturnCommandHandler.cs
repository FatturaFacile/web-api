// <copyright file="CreditSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="CreditSalesReturnCommand"/> (Laravel "SalesReturnService::credit"): a received return is credited once,
/// with one credit note for the received quantities; asking again for a credited return changes nothing.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="returnItems">The return line repository.</param>
/// <param name="creditNotes">The credit note issuer.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreditSalesReturnCommandHandler(
    IRepository<SalesReturn> returns,
    IRepository<SalesReturnItem> returnItems,
    SalesReturnCreditNoteIssuer creditNotes,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreditSalesReturnCommand, SalesReturnDto>
{
    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(CreditSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SalesReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await returns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesReturn), id);
        if (string.Equals(salesReturn.Status, SalesReturnStatus.Credited, StringComparison.Ordinal))
        {
            return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
        }

        salesReturn.EnsureCanMoveTo(SalesReturnStatus.Credited);
        var items = await returnItems.ListAsync(i => i.SalesReturnId == id && i.QuantityReceived > 0, cancellationToken).ConfigureAwait(false);
        var (creditNote, original) = await creditNotes.IssueAsync(salesReturn, items, cancellationToken).ConfigureAwait(false);
        salesReturn.Credit(clock.UtcNow, creditNote.Id, original.Id);
        returns.Update(salesReturn);
        await events.RecordAsync(
            DocumentTypes.SalesReturn,
            salesReturn.Id,
            "credited",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["credit_note_id"] = creditNote.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(salesReturn, cancellationToken).ConfigureAwait(false);
    }
}
