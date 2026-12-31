// <copyright file="ListCustomsConsolidationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Handles <see cref="ListCustomsConsolidationsQuery"/>.</summary>
/// <param name="consolidations">The consolidations.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="store">The presentation of a dossier.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCustomsConsolidationsQueryHandler(
    IRepository<CustomsConsolidation> consolidations,
    IRepository<CustomsDossier> dossiers,
    CustomsDossierStore store,
    IMapper mapper,
    IGridQuery gridQuery)
    : IRequestHandler<ListCustomsConsolidationsQuery, GridResult<CustomsConsolidationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsConsolidationDto>> Handle(ListCustomsConsolidationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsConsolidationDto>> HandleCoreAsync(ListCustomsConsolidationsQuery request, CancellationToken cancellationToken)
    {
        var ordered = consolidations.Query().OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.Consolidations, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        if (page.Page is not { } rows)
        {
            return page.Map(mapper.Map<CustomsConsolidationDto>);
        }

        var ids = rows.Items.Select(c => (Guid?)c.Id).ToList();
        var carried = await dossiers.ListAsync(d => ids.Contains(d.ConsolidationId), cancellationToken).ConfigureAwait(false);
        var byConsolidation = carried.OrderBy(d => d.DossierNumber, StringComparer.Ordinal).ToLookup(d => d.ConsolidationId);
        return page.Map(c => mapper.Map<CustomsConsolidationDto>(c) with { Dossiers = [.. byConsolidation[c.Id].Select(store.Present)] });
    }
}
