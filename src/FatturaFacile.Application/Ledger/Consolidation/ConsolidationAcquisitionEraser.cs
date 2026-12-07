// <copyright file="ConsolidationAcquisitionEraser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Removes acquisitions together with their fair value adjustments and impairments: the soft delete of an acquisition does not cascade
/// like the foreign keys of the Laravel tables do.
/// </summary>
/// <param name="acquisitions">The acquisition repository.</param>
/// <param name="adjustments">The fair value adjustment repository.</param>
/// <param name="impairments">The impairment repository.</param>
public sealed class ConsolidationAcquisitionEraser(
    IRepository<ConsolidationAcquisition> acquisitions,
    IRepository<ConsolidationFairValueAdjustment> adjustments,
    IRepository<ConsolidationGoodwillImpairment> impairments)
{
    /// <summary>
    /// Removes an acquisition with its adjustments and impairments.
    /// </summary>
    /// <param name="acquisition">The acquisition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveAsync(ConsolidationAcquisition acquisition, CancellationToken cancellationToken)
    {
        foreach (var adjustment in await adjustments.ListAsync(a => a.AcquisitionId == acquisition.Id, cancellationToken).ConfigureAwait(false))
        {
            adjustments.Remove(adjustment);
        }

        foreach (var impairment in await impairments.ListAsync(i => i.AcquisitionId == acquisition.Id, cancellationToken).ConfigureAwait(false))
        {
            impairments.Remove(impairment);
        }

        acquisitions.Remove(acquisition);
    }

    /// <summary>
    /// Removes all the acquisitions of a group with their adjustments and impairments.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveOfGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        foreach (var acquisition in await acquisitions.ListAsync(a => a.GroupId == groupId, cancellationToken).ConfigureAwait(false))
        {
            await RemoveAsync(acquisition, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Removes the acquisitions of a company in a group with their adjustments and impairments.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="tenantId">The tenant of the acquired company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveOfMemberAsync(Guid groupId, Guid tenantId, CancellationToken cancellationToken)
    {
        foreach (var acquisition in await acquisitions.ListAsync(a => a.GroupId == groupId && a.MemberTenantId == tenantId, cancellationToken).ConfigureAwait(false))
        {
            await RemoveAsync(acquisition, cancellationToken).ConfigureAwait(false);
        }
    }
}
