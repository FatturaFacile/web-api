// <copyright file="GroupLotViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads and presents the lots of a perimeter.</summary>
/// <param name="lots">The lots.</param>
/// <param name="nodes">The entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GroupLotViews(IRepository<InventoryProfitLot> lots, IRepository<OwnershipNode> nodes, IMapper mapper)
{
    /// <summary>Loads a lot.</summary>
    /// <param name="id">The lot.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The stored row.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such lot.</exception>
    public async Task<InventoryProfitLot> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw GroupConsolidationErrors.LotNotFound();

    /// <summary>The lots of a perimeter, oldest first.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The stored rows, ordered.</returns>
    public async Task<IReadOnlyList<InventoryProfitLot>> LoadAsync(Guid perimeterId, CancellationToken cancellationToken) =>
    [
        .. (await lots.ListAsync(l => l.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id),
    ];

    /// <summary>Presents lots with the names of the parties.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="rows">The lots.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<LotDto>> ViewAsync(Guid perimeterId, IReadOnlyList<InventoryProfitLot> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ViewCoreAsync(perimeterId, rows, cancellationToken);
    }

    private async Task<IReadOnlyList<LotDto>> ViewCoreAsync(Guid perimeterId, IReadOnlyList<InventoryProfitLot> rows, CancellationToken cancellationToken)
    {
        var names = (await nodes.ListAsync(n => n.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Name);
        return
        [
            .. rows.Select(r => mapper.Map<LotDto>(r) with
            {
                SellerName = names.GetValueOrDefault(r.SellerNodeId) ?? string.Empty,
                BuyerName = names.GetValueOrDefault(r.BuyerNodeId) ?? string.Empty,
            }),
        ];
    }
}
