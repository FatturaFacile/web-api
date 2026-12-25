// <copyright file="GetRunDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetRunDossierQuery"/>.</summary>
/// <param name="writer">The runs.</param>
/// <param name="store">The store.</param>
public sealed class GetRunDossierQueryHandler(RunWriter writer, DossierStore store) : IRequestHandler<GetRunDossierQuery, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GetRunDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GetRunDossierQuery request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var dossier = await store.FindForRunAsync(run.Id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.DossierNotFound();
        return await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
