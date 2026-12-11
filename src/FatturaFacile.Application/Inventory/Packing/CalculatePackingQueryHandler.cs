// <copyright file="CalculatePackingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Handles <see cref="CalculatePackingQuery"/> (the legacy "StockPackingController@calculate").
/// </summary>
/// <param name="items">The stock items.</param>
public sealed class CalculatePackingQueryHandler(IRepository<StockItem> items)
    : IRequestHandler<CalculatePackingQuery, PackingPlanDto>
{
    /// <inheritdoc/>
    public Task<PackingPlanDto> Handle(CalculatePackingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingPlanDto> HandleCoreAsync(CalculatePackingQuery query, CancellationToken cancellationToken)
    {
        var lines = query.Items.Value!;
        var ids = lines.Select(l => l.StockItemId.Value!.Value).Distinct().ToArray();
        var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var resolved = new List<(StockItem Item, decimal Quantity)>(lines.Count);
        foreach (var line in lines)
        {
            var id = line.StockItemId.Value!.Value;
            resolved.Add((found.GetValueOrDefault(id) ?? throw EntityNotFoundException.For(nameof(StockItem), id), line.Quantity.Value!.Value));
        }

        return PackagingCalculator.ForLines(resolved);
    }
}
