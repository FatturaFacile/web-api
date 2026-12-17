// <copyright file="InspectionBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Reads and describes inspections.</summary>
/// <param name="inspections">The inspections.</param>
/// <param name="measurements">The measurements.</param>
/// <param name="plans">The plan book.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InspectionBook(
    IRepository<QualityInspection> inspections,
    IRepository<QualityInspectionMeasurement> measurements,
    ControlPlanBook plans,
    NonconformityJournal journal,
    IMapper mapper)
{
    /// <summary>Gets an inspection or fails.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored inspection.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The inspection does not exist.</exception>
    public async Task<QualityInspection> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await inspections.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw InspectionErrors.InspectionNotFound();

    /// <summary>Gets an inspection that accepts measurements.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open inspection.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The inspection is closed.</exception>
    public async Task<QualityInspection> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var inspection = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var closed = string.Equals(inspection.Status, QualityInspectionVocabulary.Completed, StringComparison.Ordinal)
            || string.Equals(inspection.Status, QualityInspectionVocabulary.Cancelled, StringComparison.Ordinal);
        return closed ? throw InspectionErrors.InspectionClosed() : inspection;
    }

    /// <summary>Describes an inspection without its detail.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <returns>The view.</returns>
    public InspectionDto Describe(QualityInspection inspection) => mapper.Map<InspectionDto>(inspection);

    /// <summary>Describes an inspection with plan, parameters and measurements.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="recorded">The measurements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<InspectionDto> DescribeDetailAsync(QualityInspection inspection, IEnumerable<QualityInspectionMeasurement> recorded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return DescribeCoreAsync(inspection, recorded, cancellationToken);
    }

    /// <summary>Describes an inspection loading its measurements.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<InspectionDto> DescribeDetailAsync(QualityInspection inspection, CancellationToken cancellationToken) =>
        await DescribeDetailAsync(inspection, await MeasurementsAsync(inspection, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the measurements of an inspection.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The measurements.</returns>
    public Task<IReadOnlyList<QualityInspectionMeasurement>> MeasurementsAsync(QualityInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        var id = inspection.Id;
        return measurements.ListAsync(m => m.InspectionId == id, cancellationToken);
    }

    /// <summary>Records an inspection event in the audit ledger.</summary>
    /// <param name="action">The action.</param>
    /// <param name="inspection">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(string action, QualityInspection inspection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["number"] = inspection.Number,
            ["status"] = inspection.Status,
            ["result"] = inspection.Result,
            ["sample_size"] = inspection.SampleSize.ToString(CultureInfo.InvariantCulture),
        };
        return journal.AuditAsync(action, nameof(QualityInspection), inspection.Id, details, cancellationToken);
    }

    private async Task<InspectionDto> DescribeCoreAsync(QualityInspection inspection, IEnumerable<QualityInspectionMeasurement> recorded, CancellationToken cancellationToken)
    {
        var plan = await plans.RequireAsync(inspection.ControlPlanId, cancellationToken).ConfigureAwait(false);
        var parameters = await plans.ParametersAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        return Describe(inspection) with
        {
            Plan = mapper.Map<InspectionPlanDto>(plan),
            Parameters = [.. parameters.Select(mapper.Map<ControlPlanParameterDto>)],
            Measurements = [.. recorded.OrderBy(m => m.SampleIndex).ThenBy(m => m.ParameterId).Select(mapper.Map<InspectionMeasurementDto>)],
        };
    }
}
