// <copyright file="ListBomsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Lists the revisions.</summary>
/// <param name="boms">The boms.</param>
/// <param name="items">The items.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The gridQuery.</param>
public sealed class ListBomsQueryHandler(IRepository<BillOfMaterials> boms, IRepository<ManufacturingItem> items, BomReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListBomsQuery, GridResult<BomDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BomDto>> Handle(ListBomsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BomDto>> HandleCoreAsync(ListBomsQuery request, CancellationToken cancellationToken)
    {
        var selection = boms.Query();
        if (Guid.TryParse(request.MfgItemId, out var itemId))
        {
            selection = selection.Where(b => b.ItemId == itemId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(b => b.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
        #pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to LOWER in SQL.
            var term = request.Search.Trim().ToLowerInvariant();
            var matching = items.Query().Where(i => i.ItemCode.ToLower().Contains(term) || i.Name.ToLower().Contains(term)).Select(i => i.Id);
            selection = selection.Where(b => b.BomNumber.ToLower().Contains(term) || b.Name.ToLower().Contains(term) || matching.Contains(b.ItemId));
        #pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var ordered = selection.OrderBy(b => b.BomNumber).ThenByDescending(b => b.Version);
        var result = await gridQuery.ExecuteAsync(ordered, BomListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result.Map(_ => new BomDto());
        }

        var described = await reader.DescribeAsync([.. page.Items], withLines: false, cancellationToken).ConfigureAwait(false);
        var byId = described.ToDictionary(d => d.Id);
        return result.Map(b => byId[b.Id]);
    }
}
