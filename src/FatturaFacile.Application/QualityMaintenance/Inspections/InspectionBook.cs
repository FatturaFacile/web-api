// <copyright file="InspectionBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Loads and describes inspections.</summary>
/// <param name="inspections">The inspections.</param>
/// <param name="results">The results.</param>
/// <param name="plans">The plans.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InspectionBook(IRepository<QmcInspection> inspections, IRepository<QmcInspectionResult> results, IRepository<QmcInspectionPlan> plans, IMapper mapper)
{
    /// <summary>Loads an inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QmcInspection> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await inspections.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QmcErrors.InspectionNotFound();

    /// <summary>Loads an inspection that can still change.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It is completed.</exception>
    public async Task<QmcInspection> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var inspection = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return QmcVocabulary.OpenInspectionStatuses.Contains(inspection.Status, StringComparer.Ordinal)
            ? inspection
            : throw QmcErrors.InspectionClosed(inspection.Status);
    }

    /// <summary>Lists the results of an inspection in order.</summary>
    /// <param name="inspectionId">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The results.</returns>
    public async Task<IReadOnlyList<QmcInspectionResult>> ResultsAsync(Guid inspectionId, CancellationToken cancellationToken)
    {
        var found = await results.ListAsync(x => x.InspectionId == inspectionId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(x => x.SortOrder).ThenBy(x => x.CharacteristicCode, StringComparer.Ordinal)];
    }

    /// <summary>Describes an inspection without its results.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="plan">The plan, when known.</param>
    /// <returns>The description.</returns>
    public InspectionDto Summarize(QmcInspection inspection, QmcInspectionPlan? plan) =>
        mapper.Map<InspectionDto>(inspection) with { PlanCode = plan?.Code, PlanName = plan?.Name };

    /// <summary>Describes an inspection with its results.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<InspectionDto> DescribeAsync(QmcInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return DescribeCoreAsync(inspection, cancellationToken);
    }

    private async Task<InspectionDto> DescribeCoreAsync(QmcInspection inspection, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(inspection.PlanId, cancellationToken).ConfigureAwait(false);
        var rows = await ResultsAsync(inspection.Id, cancellationToken).ConfigureAwait(false);
        var summary = new InspectionSummaryDto(
            rows.Count,
            rows.Count(x => x.Outcome is not null),
            rows.Count(x => string.Equals(x.Outcome, QmcVocabulary.Fail, StringComparison.Ordinal)),
            rows.Count(x => string.Equals(x.Outcome, QmcVocabulary.Warning, StringComparison.Ordinal)));
        return Summarize(inspection, plan) with { Summary = summary, Results = [.. rows.Select(mapper.Map<InspectionResultDto>)] };
    }
}
