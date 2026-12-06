// <copyright file="ConfirmDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="ConfirmDeliveryNoteCommand"/>: the goods must have left (422 on "status" for a draft note), the
/// shipping status becomes delivered, the first delivery time is kept and the timeline records the confirmation.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="clock">The clock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmDeliveryNoteCommandHandler(
    IRepository<DeliveryNote> notes,
    IDocumentEventRecorder events,
    IDateTimeProvider clock,
    DeliveryNoteAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmDeliveryNoteCommand, DeliveryNoteDto>
{
    /// <inheritdoc/>
    public Task<DeliveryNoteDto> Handle(ConfirmDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DeliveryNoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeliveryNote), id);
        DeliveryNoteLifecycleRules.AssertConfirmable(note);
        note.ConfirmDelivery(clock.UtcNow);
        await events.RecordAsync(DocumentTypes.DeliveryNote, note.Id, "delivered", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(note, withContact: false, cancellationToken).ConfigureAwait(false);
    }
}
