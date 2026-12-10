// <copyright file="ListPromotionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Handles <see cref="ListPromotionsQuery"/> (Laravel "PricingCrudController::index"): the promotions of the tenant, newest first.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPromotionsQueryHandler(
    IRepository<Promotion> promotions,
    IGridQuery gridQuery) : IRequestHandler<ListPromotionsQuery, GridResult<PromotionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PromotionDto>> Handle(ListPromotionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool? ParseFlag(string value) => value switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    private async Task<GridResult<PromotionDto>> HandleCoreAsync(ListPromotionsQuery request, CancellationToken cancellationToken)
    {
        var source = promotions.Query();
        if (!string.IsNullOrWhiteSpace(request.Type))
        {
            var type = request.Type;
            source = source.Where(p => p.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(request.IsActive))
        {
            var active = ParseFlag(request.IsActive);
            source = active is { } flag ? source.Where(p => p.IsActive == flag) : source.Where(_ => false);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id), PromotionGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PromotionDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<PromotionDto>([.. page.Items.Select(PromotionPresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
