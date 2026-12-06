// <copyright file="ApprovalMatrixReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// Reads the approval matrices of the tenant with their cost center and tiers.
/// </summary>
/// <param name="matrices">The matrices (tenant scoped).</param>
/// <param name="rules">The rules of the matrices.</param>
/// <param name="tiers">The tiers of the matrices.</param>
public sealed class ApprovalMatrixReader(IRepository<ApprovalMatrix> matrices, IRepository<ApprovalMatrixRule> rules, IRepository<ApprovalMatrixTier> tiers)
{
    /// <summary>
    /// Lists the active matrices of some document kinds, by name.
    /// </summary>
    /// <param name="storedTypes">The stored classes of the documents (see <see cref="ApprovalMatrixTargets.StoredType"/>).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrices with their tiers.</returns>
    public Task<IReadOnlyList<ApprovalMatrixView>> ActiveAsync(IReadOnlyCollection<string> storedTypes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(storedTypes);
        return ActiveCoreAsync(storedTypes, cancellationToken);
    }

    /// <summary>
    /// Loads a matrix of some document kinds for change.
    /// </summary>
    /// <param name="id">The matrix.</param>
    /// <param name="storedTypes">The stored classes of the documents the matrix has to govern.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked matrix.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The matrix does not exist, is of another tenant or governs another document.</exception>
    public Task<ApprovalMatrix> RequireAsync(Guid id, IReadOnlyCollection<string> storedTypes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(storedTypes);
        return RequireCoreAsync(id, storedTypes, cancellationToken);
    }

    private async Task<IReadOnlyList<ApprovalMatrixView>> ActiveCoreAsync(IReadOnlyCollection<string> storedTypes, CancellationToken cancellationToken)
    {
        var found = await matrices.ListAsync(m => m.IsActive && storedTypes.Contains(m.TargetEntityType), cancellationToken).ConfigureAwait(false);
        var ids = found.Select(m => m.Id).ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var costCenters = (await rules.ListAsync(r => ids.Contains(r.ApprovalMatrixId) && r.CostCenterId != null, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.CreatedAt)
            .GroupBy(r => r.ApprovalMatrixId)
            .ToDictionary(g => g.Key, g => g.First().CostCenterId);
        var levels = (await tiers.ListAsync(t => ids.Contains(t.ApprovalMatrixId), cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.TierLevel)
            .ToLookup(t => t.ApprovalMatrixId);
        return [.. found.OrderBy(m => m.Name, StringComparer.Ordinal).Select(m => new ApprovalMatrixView(m, costCenters.GetValueOrDefault(m.Id), [.. levels[m.Id]]))];
    }

    private async Task<ApprovalMatrix> RequireCoreAsync(Guid id, IReadOnlyCollection<string> storedTypes, CancellationToken cancellationToken)
    {
        var matrix = await matrices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return matrix is not null && storedTypes.Contains(matrix.TargetEntityType, StringComparer.Ordinal)
            ? matrix
            : throw ProcurementErrors.ApprovalMatrixMissing();
    }
}
