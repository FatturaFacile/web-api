// <copyright file="GetDeliveryNoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="GetDeliveryNoteQuery"/>.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GetDeliveryNoteQueryHandler(IRepository<DeliveryNote> notes, DeliveryNoteAssembler assembler) : IRequestHandler<GetDeliveryNoteQuery, DeliveryNoteDto>
{
    /// <inheritdoc/>
    public Task<DeliveryNoteDto> Handle(GetDeliveryNoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DeliveryNoteDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeliveryNote), id);
        return await assembler.AssembleAsync(note, withContact: true, cancellationToken).ConfigureAwait(false);
    }
}
