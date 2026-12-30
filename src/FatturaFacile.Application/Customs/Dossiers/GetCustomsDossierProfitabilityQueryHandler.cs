// <copyright file="GetCustomsDossierProfitabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Handles <see cref="GetCustomsDossierProfitabilityQuery"/>.</summary>
/// <param name="store">The dossiers.</param>
/// <param name="gate">Who may see costs and results.</param>
public sealed class GetCustomsDossierProfitabilityQueryHandler(CustomsDossierStore store, CustomsProfitabilityGate gate)
    : IRequestHandler<GetCustomsDossierProfitabilityQuery, CustomsDossierProfitabilityDto>
{
    /// <inheritdoc/>
    public Task<CustomsDossierProfitabilityDto> Handle(GetCustomsDossierProfitabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsDossierProfitabilityDto> HandleCoreAsync(GetCustomsDossierProfitabilityQuery request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!await gate.IsAllowedAsync(cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.ProfitabilityForbidden();
        }

        var charges = await store.ChargesAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return CustomsDossierCalculator.Profitability(dossier.Currency, charges);
    }
}
