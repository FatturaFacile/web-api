// <copyright file="IssuePenaltyNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Handles <see cref="IssuePenaltyNoteCommand"/>.</summary>
/// <param name="notes">The debit notes.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class IssuePenaltyNoteCommandHandler(IRepository<PenaltyDebitNote> notes, IMapper mapper, TimeProvider time)
    : IRequestHandler<IssuePenaltyNoteCommand, PenaltyNoteDto>
{
    /// <inheritdoc/>
    public Task<PenaltyNoteDto> Handle(IssuePenaltyNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PenaltyNoteDto> HandleCoreAsync(IssuePenaltyNoteCommand request, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.PenaltyNoteNotFound();
        if (!string.Equals(note.Status, PenaltyDebitNote.Draft, StringComparison.Ordinal))
        {
            throw CollectionErrors.PenaltyNoteStatus(note.Status);
        }

        note.Issue(DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime));
        notes.Update(note);
        return mapper.Map<PenaltyNoteDto>(note);
    }
}
