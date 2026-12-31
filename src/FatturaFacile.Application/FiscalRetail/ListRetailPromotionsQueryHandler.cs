// <copyright file="ListRetailPromotionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListRetailPromotionsQuery"/>.</summary>
/// <param name="promotions">The promotions.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetailPromotionsQueryHandler(IRepository<RetailPromotion> promotions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRetailPromotionsQuery, GridResult<RetailPromotionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RetailPromotionDto>> Handle(ListRetailPromotionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RetailPromotionDto>> HandleCoreAsync(ListRetailPromotionsQuery request, CancellationToken cancellationToken)
    {
        var source = promotions.Query();
        if (request.Type is { } type)
        {
            source = source.Where(p => p.Type == type);
        }

        if (request.IsActive is { } active)
        {
            source = source.Where(p => p.IsActive == active);
        }

        var ordered = source.OrderByDescending(p => p.Priority).ThenBy(p => p.Name).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RetailPromotionListings.Promotions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RetailPromotionDto>);
    }
}
