// <copyright file="QmsKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Computes the quality indicators of a period.</summary>
/// <param name="inspections">The inspections.</param>
/// <param name="results">The inspection results.</param>
/// <param name="ncrs">The non-conformities.</param>
/// <param name="ncrDetails">Their costs.</param>
/// <param name="overdueItems">The counter of overdue items.</param>
/// <param name="instruments">The instruments.</param>
public sealed class QmsKpiCalculator(
    IRepository<QmcInspection> inspections,
    IRepository<QmcInspectionResult> results,
    IRepository<QualityNonconformity> ncrs,
    IRepository<QmcNcrDetail> ncrDetails,
    QmcOverdueCounter overdueItems,
    IRepository<QualityInstrument> instruments)
{
    /// <summary>Computes the indicators.</summary>
    /// <param name="period">The period.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The indicators.</returns>
    public Task<QmsKpiDto> CalculateAsync(QmcKpiPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return CalculateCoreAsync(period, today, cancellationToken);
    }

    private async Task<QmsKpiDto> CalculateCoreAsync(QmcKpiPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        var start = period.Start;
        var end = period.End;
        var statuses = QmcVocabulary.FinalInspectionStatuses;
        var completed = await inspections.ListAsync(x => statuses.Contains(x.Status) && x.CompletedAt >= start && x.CompletedAt < end, cancellationToken).ConfigureAwait(false);
        var ids = completed.Select(x => x.Id).ToList();
        var failed = (await results.ListAsync(x => ids.Contains(x.InspectionId) && x.Outcome == QmcVocabulary.Fail, cancellationToken).ConfigureAwait(false))
            .Select(x => x.InspectionId)
            .ToHashSet();
        var passed = completed.Count(x => string.Equals(x.Status, QmcVocabulary.Passed, StringComparison.Ordinal));
        var firstPass = completed.Count(x => string.Equals(x.Status, QmcVocabulary.Passed, StringComparison.Ordinal) && !failed.Contains(x.Id));
        var conditional = completed.Count(x => string.Equals(x.Status, QmcVocabulary.ConditionallyApproved, StringComparison.Ordinal));
        var rejected = completed.Count(x => string.Equals(x.Status, QmcVocabulary.Rejected, StringComparison.Ordinal));
        var overdue = await overdueItems.CountAsync(today, cancellationToken).ConfigureAwait(false);
        var calibration = (await instruments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Select(x => InstrumentBook.CalibrationStatus(x, today))
            .ToList();

        return new QmsKpiDto
        {
            Period = period.Dto,
            InspectionsCompleted = completed.Count,
            FpyPct = QmcPercent.Of(firstPass, completed.Count),
            PassRatePct = QmcPercent.Of(passed + conditional, completed.Count),
            FailRatePct = QmcPercent.Of(rejected, completed.Count),
            OpenNcrBySeverity = await SeveritiesAsync(cancellationToken).ConfigureAwait(false),
            OverdueCapa8d = overdue.CapaActions + overdue.EightDReports + overdue.EightDActions,
            OverdueCapa8dBreakdown = overdue,
            Copq = await CostAsync(period, cancellationToken).ConfigureAwait(false),
            InstrumentsDueSoon = calibration.Count(x => string.Equals(x, "due_soon", StringComparison.Ordinal)),
            InstrumentsOverdue = calibration.Count(x => string.Equals(x, "overdue", StringComparison.Ordinal)),
            InstrumentsOutOfService = calibration.Count(x => x is not ("valid" or "due_soon" or "overdue")),
        };
    }

    private async Task<QmcSeverityCountsDto> SeveritiesAsync(CancellationToken cancellationToken)
    {
        var statuses = QualityVocabulary.OpenStatuses;
        var open = await ncrs.ListAsync(x => statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        int Count(string severity) => open.Count(x => string.Equals(x.Severity, severity, StringComparison.Ordinal));
        return new QmcSeverityCountsDto
        {
            Minor = Count(QualityVocabulary.Minor),
            Major = Count(QualityVocabulary.Major),
            Critical = Count(QualityVocabulary.Critical),
        };
    }

    private async Task<QmcCopqDto> CostAsync(QmcKpiPeriod period, CancellationToken cancellationToken)
    {
        var from = period.From;
        var to = period.To;
        var detected = await ncrs.ListAsync(x => x.DetectedAt >= from && x.DetectedAt <= to, cancellationToken).ConfigureAwait(false);
        var ids = detected.Select(x => x.Id).ToList();
        var open = detected.Where(x => QualityVocabulary.OpenStatuses.Contains(x.Status, StringComparer.Ordinal)).Select(x => x.Id).ToHashSet();
        var costs = await ncrDetails.ListAsync(x => ids.Contains(x.NcrId), cancellationToken).ConfigureAwait(false);
        var actual = costs.Sum(x => x.ActualCost);
        var estimated = costs.Where(x => open.Contains(x.NcrId)).Sum(x => x.EstimatedCost);
        return new QmcCopqDto
        {
            ActualCost = QmcPercent.Round(actual),
            EstimatedOpenCost = QmcPercent.Round(estimated),
            Total = QmcPercent.Round(actual + estimated),
        };
    }
}
