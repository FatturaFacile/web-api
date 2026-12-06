// <copyright file="DispatchDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="DispatchDeliveryNoteCommand"/>: a note leaves once (422 on "status" when it already did), it is issued
/// through <see cref="DeliveryNoteDispatcher"/> and the timeline records the dispatch. Deferred until the inventory and
/// receivables slices are migrated: the stock of the tracked products does not leave the warehouse, the order
/// reservations are not released and the credit block of delivery notes is not enforced.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DispatchDeliveryNoteCommandHandler(
    IRepository<DeliveryNote> notes,
    DeliveryNoteDispatcher dispatcher,
    IDocumentEventRecorder events,
    DeliveryNoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DispatchDeliveryNoteCommand, DeliveryNoteDto>
{
    /// <inheritdoc/>
    public Task<DeliveryNoteDto> Handle(DispatchDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DeliveryNoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeliveryNote), id);
        DeliveryNoteLifecycleRules.AssertDispatchable(note);
        await dispatcher.DispatchAsync(note, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.DeliveryNote, note.Id, "dispatched", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(note, withContact: false, cancellationToken).ConfigureAwait(false);
    }
}
