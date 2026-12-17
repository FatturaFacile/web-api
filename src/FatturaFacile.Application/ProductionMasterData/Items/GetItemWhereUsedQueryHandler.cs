// <copyright file="GetItemWhereUsedQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Items;

/// <summary>Lists where an item is used.</summary>
/// <param name="items">The items.</param>
/// <param name="boms">The bills.</param>
/// <param name="components">The bill lines.</param>
/// <param name="reader">The bill reader.</param>
public sealed class GetItemWhereUsedQueryHandler(
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<BillOfMaterialsComponent> components,
    BomReader reader) : IRequestHandler<GetItemWhereUsedQuery, IReadOnlyList<BomDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<BomDto>> Handle(GetItemWhereUsedQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<BomDto>> HandleCoreAsync(GetItemWhereUsedQuery request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        var bomIds = (await components.ListAsync(c => c.ComponentItemId == item.Id, cancellationToken).ConfigureAwait(false))
            .Select(c => c.BomId).Distinct().ToList();
        var rows = await boms.ListAsync(b => bomIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderBy(b => b.BomNumber, StringComparer.Ordinal).ThenByDescending(b => b.Version).ToList();
        return await reader.DescribeAsync(ordered, withLines: false, cancellationToken).ConfigureAwait(false);
    }
}
