// <copyright file="LandedCostAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Loads the landed costs of the tenant and company and presents them.
/// </summary>
/// <param name="costs">The landed costs.</param>
/// <param name="allocations">The allocations.</param>
public sealed class LandedCostAccess(IRepository<LandedCost> costs, IRepository<LandedCostAllocation> allocations)
{
    /// <summary>
    /// Loads a landed cost.
    /// </summary>
    /// <param name="id">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked landed cost.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The landed cost does not exist (404).</exception>
    public Task<LandedCost> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Loads the allocations of a landed cost.
    /// </summary>
    /// <param name="landedCostId">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations.</returns>
    public Task<IReadOnlyList<LandedCostAllocation>> AllocationsOfAsync(Guid landedCostId, CancellationToken cancellationToken) =>
        allocations.ListAsync(a => a.LandedCostId == landedCostId, cancellationToken);

    /// <summary>
    /// Builds the resource of a landed cost with its allocations.
    /// </summary>
    /// <param name="cost">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<LandedCostDto> PresentAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cost);
        return PresentCoreAsync(cost, cancellationToken);
    }

    private async Task<LandedCost> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await costs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LandedCostErrors.Missing();

    private async Task<LandedCostDto> PresentCoreAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        var rows = await AllocationsOfAsync(cost.Id, cancellationToken).ConfigureAwait(false);
        return LandedCostPresenter.Map(cost, rows.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id));
    }
}
