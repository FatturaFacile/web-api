// <copyright file="GetStatutoryDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryDossierQuery"/>.</summary>
/// <param name="access">The dossiers.</param>
/// <param name="views">The views.</param>
public sealed class GetStatutoryDossierQueryHandler(DossierAccess access, DossierViews views) : IRequestHandler<GetStatutoryDossierQuery, DossierDetailDto>
{
    /// <inheritdoc/>
    public Task<DossierDetailDto> Handle(GetStatutoryDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDetailDto> HandleCoreAsync(GetStatutoryDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
