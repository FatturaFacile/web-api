// <copyright file="ReceiveDefectiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.AdvanceReplacements;

/// <summary>
/// Handles <see cref="ReceiveDefectiveCommand"/> (Laravel "AdvanceReplacementService::receiveDefective"): the commitment of a pending
/// replacement closes without penalty, and the customer return it answers moves to received when it is still requested or approved.
/// </summary>
/// <param name="reader">The advance replacement reader.</param>
/// <param name="replacements">The advance replacements.</param>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveDefectiveCommandHandler(
    AdvanceReplacementReader reader,
    IRepository<AdvanceReplacement> replacements,
    IRepository<CustomerReturn> customerReturns,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveDefectiveCommand, AdvanceReplacementDto>
{
    /// <inheritdoc/>
    public Task<AdvanceReplacementDto> Handle(ReceiveDefectiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdvanceReplacementDto> HandleCoreAsync(ReceiveDefectiveCommand command, CancellationToken cancellationToken)
    {
        var replacement = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(replacement.Status, AdvanceReplacementStatuses.PendingDefectiveReturn, StringComparison.Ordinal))
        {
            throw ReturnsErrors.Transition(replacement.Status, AdvanceReplacementStatuses.DefectiveReceived);
        }

        var now = clock.UtcNow;
        replacement.ReceiveDefective(now, command.Notes.Value);
        replacements.Update(replacement);
        if (replacement.CustomerReturnId is { } returnId
            && await customerReturns.GetByIdAsync(returnId, cancellationToken).ConfigureAwait(false) is { } customerReturn
            && (string.Equals(customerReturn.Status, CustomerReturnStatuses.Requested, StringComparison.Ordinal)
                || string.Equals(customerReturn.Status, CustomerReturnStatuses.Approved, StringComparison.Ordinal)))
        {
            customerReturn.MarkReceived(now);
            customerReturns.Update(customerReturn);
        }

        await events.RecordAsync(CreateAdvanceReplacementCommandHandler.EventType, replacement.Id, "advance_replacement_defective_received", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(replacement, cancellationToken).ConfigureAwait(false);
    }
}
