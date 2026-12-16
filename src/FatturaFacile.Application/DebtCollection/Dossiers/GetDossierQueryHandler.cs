// <copyright file="GetDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="GetDossierQuery"/>.</summary>
/// <param name="reader">The dossier reader.</param>
public sealed class GetDossierQueryHandler(DunningDossierReader reader) : IRequestHandler<GetDossierQuery, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GetDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GetDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
