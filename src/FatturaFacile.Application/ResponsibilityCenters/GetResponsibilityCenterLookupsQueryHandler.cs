// <copyright file="GetResponsibilityCenterLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="GetResponsibilityCenterLookupsQuery"/>.</summary>
/// <param name="costCenters">The cost centers.</param>
/// <param name="companies">The companies.</param>
public sealed class GetResponsibilityCenterLookupsQueryHandler(IRepository<ControllingCostCenter> costCenters, IRepository<Company> companies)
    : IRequestHandler<GetResponsibilityCenterLookupsQuery, ResponsibilityCenterLookupsDto>
{
    /// <inheritdoc/>
    public Task<ResponsibilityCenterLookupsDto> Handle(GetResponsibilityCenterLookupsQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<ResponsibilityCenterLookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var centers = await costCenters.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var own = await companies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return new ResponsibilityCenterLookupsDto(
            ResponsibilityCenterVocabulary.CenterTypes,
            ResponsibilityCenterVocabulary.PricingRules,
            [.. centers.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => new CostCenterOptionDto(c.Id, c.Code, c.Name))],
            [.. own.Select(c => new CompanyOptionDto(c.Id, c.TradeName ?? c.LegalName, c.Country, c.Currency)).OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)],
            ResponsibilityCenterVocabulary.Currencies);
    }
}
