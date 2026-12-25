// <copyright file="GetDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetDossierQuery"/>.</summary>
/// <param name="store">The store.</param>
public sealed class GetDossierQueryHandler(DossierStore store) : IRequestHandler<GetDossierQuery, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GetDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GetDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
