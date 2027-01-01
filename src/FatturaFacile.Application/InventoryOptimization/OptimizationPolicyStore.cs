// <copyright file="OptimizationPolicyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization policy store.</summary>
/// <param name="policies">The policies.</param>
public sealed class OptimizationPolicyStore(IRepository<OptimizationPolicy> policies)
{
    /// <summary>Runs the levels operation.</summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyDictionary<string, double> Levels(OptimizationPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var own = string.IsNullOrEmpty(policy.ServiceLevels) ? null : JsonSerializer.Deserialize<Dictionary<string, double>>(policy.ServiceLevels);
        return OptimizationVocabulary.Quadrants.ToDictionary(
            q => q,
            q => own is not null && own.TryGetValue(q, out var level) ? level : OptimizationVocabulary.DefaultServiceLevels[q],
            StringComparer.Ordinal);
    }

    /// <summary>Runs the merge operation.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="incoming">The incoming.</param>
    /// <returns>The result.</returns>
    public static string Merge(OptimizationPolicy policy, IReadOnlyDictionary<string, double> incoming)
    {
        ArgumentNullException.ThrowIfNull(incoming);
        var current = Levels(policy);
        return JsonSerializer.Serialize(OptimizationVocabulary.Quadrants.ToDictionary(
            q => q,
            q => Math.Round(incoming.TryGetValue(q, out var level) ? level : current[q], 3, MidpointRounding.AwayFromZero),
            StringComparer.Ordinal));
    }

    /// <summary>Runs the default async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<OptimizationPolicy> DefaultAsync(CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(p => p.WarehouseId == null, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : new OptimizationPolicy();
    }

    /// <summary>Runs the for warehouse async operation.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<OptimizationPolicy> ForWarehouseAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId is not null)
        {
            var own = await policies.ListAsync(p => p.WarehouseId == warehouseId && p.IsActive, cancellationToken).ConfigureAwait(false);
            if (own.Count > 0)
            {
                return own[0];
            }
        }

        return await DefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Runs the warehouse policies async operation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<OptimizationPolicy>> WarehousePoliciesAsync(CancellationToken cancellationToken) =>
        [.. (await policies.ListAsync(p => p.WarehouseId != null, cancellationToken).ConfigureAwait(false)).OrderBy(p => p.CreatedAt)];

    /// <summary>Runs the for update async operation.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<(OptimizationPolicy Policy, bool IsNew)> ForUpdateAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await policies.ListAsync(p => p.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? (rows[0], false) : (new OptimizationPolicy { WarehouseId = warehouseId }, true);
    }

    /// <summary>Runs the stage async operation.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="isNew">The is new.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task StageAsync(OptimizationPolicy policy, bool isNew, CancellationToken cancellationToken)
    {
        if (isNew)
        {
            await policies.AddAsync(policy, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(policy);
        }
    }
}
