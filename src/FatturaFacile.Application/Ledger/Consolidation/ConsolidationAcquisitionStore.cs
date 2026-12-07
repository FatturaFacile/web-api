// <copyright file="ConsolidationAcquisitionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Loads an acquisition for the handlers that work on one acquisition, and builds the DTOs of acquisitions with their fair value
/// adjustments and impairments. A missing acquisition (or one of another tenant) is a 404.
/// </summary>
/// <param name="acquisitions">The acquisition repository.</param>
/// <param name="adjustments">The fair value adjustment repository.</param>
/// <param name="impairments">The impairment repository.</param>
public sealed class ConsolidationAcquisitionStore(
    IRepository<ConsolidationAcquisition> acquisitions,
    IRepository<ConsolidationFairValueAdjustment> adjustments,
    IRepository<ConsolidationGoodwillImpairment> impairments)
{
    /// <summary>
    /// Loads an acquisition.
    /// </summary>
    /// <param name="id">The acquisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acquisition.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The acquisition does not exist.</exception>
    public async Task<ConsolidationAcquisition> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await acquisitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingAcquisition();

    /// <summary>
    /// Loads the acquisitions of a group, the oldest first, with their adjustments and impairments.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public async Task<IReadOnlyList<ConsolidationAcquisitionDto>> ListAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var rows = (await acquisitions.ListAsync(a => a.GroupId == groupId, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.AcquisitionDate)
            .ThenBy(a => a.CreatedAt)
            .ToList();
        var ids = rows.ConvertAll(a => a.Id);
        var allAdjustments = await adjustments.ListAsync(a => ids.Contains(a.AcquisitionId), cancellationToken).ConfigureAwait(false);
        var allImpairments = await impairments.ListAsync(i => ids.Contains(i.AcquisitionId), cancellationToken).ConfigureAwait(false);
        var result = new List<ConsolidationAcquisitionDto>(rows.Count);
        foreach (var acquisition in rows)
        {
            var own = allAdjustments.Where(x => x.AcquisitionId == acquisition.Id);
            var years = allImpairments.Where(x => x.AcquisitionId == acquisition.Id);
            result.Add(ConsolidationAcquisitionDto.From(acquisition, Ordered(own), years.OrderBy(x => x.FiscalYear)));
        }

        return result;
    }

    /// <summary>
    /// Builds the DTO of an acquisition with its adjustments and impairments.
    /// </summary>
    /// <param name="acquisition">The acquisition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<ConsolidationAcquisitionDto> PresentAsync(ConsolidationAcquisition acquisition, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(acquisition);
        return PresentCoreAsync(acquisition, cancellationToken);
    }

    private static IOrderedEnumerable<ConsolidationFairValueAdjustment> Ordered(IEnumerable<ConsolidationFairValueAdjustment> rows) =>
        rows.OrderBy(x => x.CreatedAt).ThenBy(x => x.AccountCode, StringComparer.Ordinal);

    private async Task<ConsolidationAcquisitionDto> PresentCoreAsync(ConsolidationAcquisition acquisition, CancellationToken cancellationToken)
    {
        var rows = await adjustments.ListAsync(a => a.AcquisitionId == acquisition.Id, cancellationToken).ConfigureAwait(false);
        var years = await impairments.ListAsync(i => i.AcquisitionId == acquisition.Id, cancellationToken).ConfigureAwait(false);
        return ConsolidationAcquisitionDto.From(
            acquisition,
            Ordered(rows),
            years.OrderBy(x => x.FiscalYear));
    }
}
