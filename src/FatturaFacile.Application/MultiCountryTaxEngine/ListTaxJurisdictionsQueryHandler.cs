// <copyright file="ListTaxJurisdictionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="ListTaxJurisdictionsQuery"/>.</summary>
/// <param name="jurisdictions">The jurisdictions.</param>
/// <param name="rates">The rates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxJurisdictionsQueryHandler(
    IRepository<TaxJurisdiction> jurisdictions,
    IRepository<TaxJurisdictionRate> rates,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListTaxJurisdictionsQuery, GridResult<TaxJurisdictionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxJurisdictionDto>> Handle(ListTaxJurisdictionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaxJurisdictionDto>> HandleCoreAsync(ListTaxJurisdictionsQuery request, CancellationToken cancellationToken)
    {
        var ordered = jurisdictions.Query().Where(j => j.IsActive).OrderBy(j => j.CountryCode).ThenBy(j => j.Id);
        var result = await gridQuery.ExecuteAsync(ordered, MultiCountryTaxListings.Jurisdictions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var active = await rates.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        var byJurisdiction = active.ToLookup(r => r.JurisdictionId);
        return result.Map(j =>
        {
            var dto = mapper.Map<TaxJurisdictionDto>(j);
            dto.RateVersions = [.. byJurisdiction[j.Id].OrderByDescending(r => r.ValidFrom).ThenBy(r => r.RateType, StringComparer.Ordinal).Select(mapper.Map<TaxRateVersionDto>)];
            return dto;
        });
    }
}
