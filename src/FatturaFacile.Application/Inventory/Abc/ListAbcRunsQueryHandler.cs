// <copyright file="ListAbcRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Handles <see cref="ListAbcRunsQuery"/>.
/// </summary>
/// <param name="runs">The stored runs.</param>
public sealed class ListAbcRunsQueryHandler(IRepository<InventoryAbcRun> runs) : IRequestHandler<ListAbcRunsQuery, IReadOnlyList<AbcRunDto>>
{
    /// <summary>
    /// The most runs a list holds.
    /// </summary>
    public const int Limit = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AbcRunDto>> Handle(ListAbcRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AbcRunDto>> HandleCoreAsync(ListAbcRunsQuery request, CancellationToken cancellationToken)
    {
        if (request.FilterRequested && request.WarehouseId is null)
        {
            return [];
        }

        var warehouseId = request.WarehouseId;
        var rows = warehouseId is { } id
            ? await runs.ListAsync(r => r.WarehouseId == id, cancellationToken).ConfigureAwait(false)
            : await runs.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Take(Limit).Select(r => AbcRunDto.From(r, items: null))];
    }
}
