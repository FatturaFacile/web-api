// <copyright file="PreviewFiscalYearDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="PreviewFiscalYearDossierQuery"/>.</summary>
/// <param name="store">The store.</param>
public sealed class PreviewFiscalYearDossierQueryHandler(DossierStore store) : IRequestHandler<PreviewFiscalYearDossierQuery, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(PreviewFiscalYearDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(PreviewFiscalYearDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.ForFiscalYearAsync(request.FiscalYear, persist: false, cancellationToken).ConfigureAwait(false);
        var view = await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
        return view with { Id = null };
    }
}
