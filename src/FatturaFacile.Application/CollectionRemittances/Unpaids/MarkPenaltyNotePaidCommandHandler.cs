// <copyright file="MarkPenaltyNotePaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Handles <see cref="MarkPenaltyNotePaidCommand"/>.</summary>
/// <param name="notes">The debit notes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class MarkPenaltyNotePaidCommandHandler(IRepository<PenaltyDebitNote> notes, IMapper mapper)
    : IRequestHandler<MarkPenaltyNotePaidCommand, PenaltyNoteDto>
{
    /// <inheritdoc/>
    public Task<PenaltyNoteDto> Handle(MarkPenaltyNotePaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PenaltyNoteDto> HandleCoreAsync(MarkPenaltyNotePaidCommand request, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.PenaltyNoteNotFound();
        if (!string.Equals(note.Status, PenaltyDebitNote.Issued, StringComparison.Ordinal))
        {
            throw CollectionErrors.PenaltyNoteStatus(note.Status);
        }

        note.MarkPaid();
        notes.Update(note);
        return mapper.Map<PenaltyNoteDto>(note);
    }
}
