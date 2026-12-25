// <copyright file="GetStatutoryNotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryNotesQuery"/>.</summary>
/// <param name="notes">The notes.</param>
/// <param name="access">The lookups of dossiers.</param>
public sealed class GetStatutoryNotesQueryHandler(IRepository<StatutoryNotes> notes, DossierAccess access) : IRequestHandler<GetStatutoryNotesQuery, NotesDto?>
{
    /// <inheritdoc/>
    public Task<NotesDto?> Handle(GetStatutoryNotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotesDto?> HandleCoreAsync(GetStatutoryNotesQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var workspace = (await notes.ListAsync(n => n.DossierId == dossier.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return workspace is null ? null : NotesViews.ToDto(workspace);
    }
}
