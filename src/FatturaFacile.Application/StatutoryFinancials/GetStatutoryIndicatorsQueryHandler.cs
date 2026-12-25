// <copyright file="GetStatutoryIndicatorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="GetStatutoryIndicatorsQuery"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="indicators">The indicators.</param>
public sealed class GetStatutoryIndicatorsQueryHandler(DossierAccess access, IndicatorService indicators)
    : IRequestHandler<GetStatutoryIndicatorsQuery, IndicatorsDto>
{
    /// <inheritdoc/>
    public Task<IndicatorsDto> Handle(GetStatutoryIndicatorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndicatorsDto> HandleCoreAsync(GetStatutoryIndicatorsQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await indicators.ComputeAsync(dossier, request.WhatIf, cancellationToken).ConfigureAwait(false);
    }
}
