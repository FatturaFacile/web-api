// <copyright file="DeleteStatutoryDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="DeleteStatutoryDossierCommand"/>.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="notes">The notes.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteStatutoryDossierCommandHandler(
    IRepository<StatutoryDossier> dossiers,
    IRepository<StatutoryNotes> notes,
    DossierAccess access,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteStatutoryDossierCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteStatutoryDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        foreach (var workspace in await notes.ListAsync(n => n.DossierId == dossier.Id, cancellationToken).ConfigureAwait(false))
        {
            notes.Remove(workspace);
        }

        dossiers.Remove(dossier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
