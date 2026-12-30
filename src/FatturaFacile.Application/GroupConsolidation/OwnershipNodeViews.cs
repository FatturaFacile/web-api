// <copyright file="OwnershipNodeViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Loads and presents the entities of the ownership trees.</summary>
/// <param name="nodes">The nodes.</param>
/// <param name="packages">The reporting packages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OwnershipNodeViews(IRepository<OwnershipNode> nodes, IRepository<ReportingPackage> packages, IMapper mapper)
{
    /// <summary>Loads a node.</summary>
    /// <param name="id">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entity found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The node does not exist.</exception>
    public async Task<OwnershipNode> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await nodes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw GroupConsolidationErrors.NodeNotFound();

    /// <summary>Loads the nodes of a perimeter, by code.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes.</returns>
    public async Task<IReadOnlyList<OwnershipNode>> RowsAsync(Guid perimeterId, CancellationToken cancellationToken) =>
        [.. (await nodes.ListAsync(n => n.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false)).OrderBy(n => n.Code, StringComparer.Ordinal)];

    /// <summary>Presents the nodes of a perimeter with their effective ownership.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public async Task<IReadOnlyList<NodeDto>> ListAsync(Guid perimeterId, CancellationToken cancellationToken) =>
        await PresentAsync(await RowsAsync(perimeterId, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Presents the nodes with their effective shares and packages.</summary>
    /// <param name="rows">The nodes of one perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<NodeDto>> PresentAsync(IReadOnlyList<OwnershipNode> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<NodeDto>> PresentCoreAsync(IReadOnlyList<OwnershipNode> rows, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. rows.Select(n => n.Id)];
        var present = (await packages.ListAsync(p => ids.Contains(p.NodeId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.NodeId)
            .ToDictionary(g => g.Key, g => g.MaxBy(p => p.ImportedAt));
        var tree = new OwnershipTree(rows);
        return
        [
            .. rows.Select(n =>
            {
                var effective = tree.Effective(n.Id);
                var package = present.GetValueOrDefault(n.Id);
                return mapper.Map<NodeDto>(n) with
                {
                    EffectiveOwnershipPct = AccrualAmounts.Text4(effective),
                    NciPct = AccrualAmounts.Text4(Math.Max(0m, 100m - effective)),
                    HasPackage = package is not null,
                    PackageSource = package?.Source,
                    PackageBalanced = package?.IsBalanced,
                };
            }),
        ];
    }
}
