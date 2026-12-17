// <copyright file="ListRoutingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Lists the routings.</summary>
/// <param name="routings">The routings.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListRoutingsQueryHandler(IRepository<ManufacturingRouting> routings, RoutingReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListRoutingsQuery, GridResult<RoutingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RoutingDto>> Handle(ListRoutingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RoutingDto>> HandleCoreAsync(ListRoutingsQuery request, CancellationToken cancellationToken)
    {
        var selection = routings.Query();
        if (Guid.TryParse(request.MfgItemId, out var itemId))
        {
            selection = selection.Where(r => r.ItemId == itemId);
        }

        var ordered = selection.OrderBy(r => r.RoutingNumber).ThenBy(r => r.Revision);
        var result = await gridQuery.ExecuteAsync(ordered, RoutingListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new RoutingDto());
        }

        var described = await reader.DescribeAsync([.. page.Items], withOperations: false, cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(r => byId[r.Id]);
    }
}
