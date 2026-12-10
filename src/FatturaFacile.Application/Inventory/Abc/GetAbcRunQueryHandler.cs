// <copyright file="GetAbcRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="GetAbcRunQuery"/>.
/// </summary>
/// <param name="runs">The stored runs.</param>
/// <param name="runItems">The stored run items.</param>
/// <param name="items">The stock items.</param>
public sealed class GetAbcRunQueryHandler(IRepository<InventoryAbcRun> runs, IRepository<InventoryAbcRunItem> runItems, IRepository<StockItem> items)
    : IRequestHandler<GetAbcRunQuery, AbcRunDto>
{
    /// <inheritdoc/>
    public Task<AbcRunDto> Handle(GetAbcRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AbcRunDto> HandleCoreAsync(GetAbcRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryAbcRun), request.Id);
        var rows = await runItems.ListAsync(i => i.InventoryAbcRunId == run.Id, cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(r => r.StockItemId).Distinct().ToArray();
        var stockItems = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var dtos = rows
            .OrderBy(r => r.Rank)
            .Select(r =>
            {
                _ = stockItems.TryGetValue(r.StockItemId, out var item);
                return new AbcRunItemDto(
                    r.StockItemId,
                    item?.Sku,
                    item?.Name,
                    r.Rank,
                    AbcRunDto.Two(r.ConsumptionValue),
                    AbcRunDto.Two(r.CumulativeShare),
                    r.AbcClass,
                    r.PreviousClass,
                    r.IsManualOverride,
                    r.IsNewItem);
            })
            .ToList();
        return AbcRunDto.From(run, dtos);
    }
}
