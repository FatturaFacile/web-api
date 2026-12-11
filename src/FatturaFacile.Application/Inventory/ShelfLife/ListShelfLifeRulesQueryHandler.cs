// <copyright file="ListShelfLifeRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Handles <see cref="ListShelfLifeRulesQuery"/> (the legacy "CustomerShelfLifeRuleController::index").
/// </summary>
/// <param name="rules">The shelf-life rules.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListShelfLifeRulesQueryHandler(IRepository<CustomerShelfLifeRule> rules, ShelfLifeRuleDtoBuilder builder, IGridQuery gridQuery)
    : IRequestHandler<ListShelfLifeRulesQuery, GridResult<CustomerShelfLifeRuleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomerShelfLifeRuleDto>> Handle(ListShelfLifeRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomerShelfLifeRuleDto>> HandleCoreAsync(ListShelfLifeRulesQuery request, CancellationToken cancellationToken)
    {
        var query = rules.Query();
        if (request.CustomerFilterRequested)
        {
            var customerId = request.CustomerId ?? Guid.Empty;
            query = query.Where(r => r.CustomerId == customerId);
        }

        if (request.SalesChannel is { } channel)
        {
            query = query.Where(r => r.SalesChannel == channel);
        }

        if (request.ItemFilterRequested)
        {
            var itemId = request.StockItemId ?? Guid.Empty;
            query = query.Where(r => r.StockItemId == itemId);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(r => r.IsActive == active);
        }

        var ordered = query.OrderByDescending(r => r.Priority).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, ShelfLifeRuleListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } current ? current.Items : [];
        var dtos = await builder.BuildAsync([.. rowsOfPage], cancellationToken).ConfigureAwait(false);
        var byId = dtos.ToDictionary(d => d.Id);
        return page.Map(r => byId[r.Id]);
    }
}
