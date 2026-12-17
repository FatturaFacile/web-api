// <copyright file="GetOeeReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Computes availability, performance and quality from the execution logs.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="machines">The machines.</param>
/// <param name="logs">The logs.</param>
/// <param name="operations">The routing operations.</param>
/// <param name="calendars">The working calendars.</param>
/// <param name="calendarStore">The calendar resolvers.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetOeeReportQueryHandler(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingOeeLog> logs,
    IRepository<ManufacturingOperation> operations,
    IRepository<ManufacturingWorkingCalendar> calendars,
    WorkingCalendarStore calendarStore,
    IDateTimeProvider clock) : IRequestHandler<GetOeeReportQuery, OeeReportDto>
{
    /// <inheritdoc/>
    public Task<OeeReportDto> Handle(GetOeeReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static OeeLogEntry Entry(ManufacturingOeeLog log) => new(
        (double)log.PlannedDowntimeMinutes,
        (double)log.UnplannedDowntimeMinutes,
        (double)log.GoodUnits,
        (double)log.ScrapUnits,
        (double)log.ReworkUnits,
        log.LossCategory ?? string.Empty);

    private static double Percent(double value) => Math.Round(value * 100d, 2, MidpointRounding.AwayFromZero);

    private static OeePeriodDto Figures(OeeBuckets buckets, IReadOnlyList<ManufacturingOeeLog> rows, (DateTimeOffset From, DateTimeOffset To) period, double ideal)
    {
        var inside = rows.Where(l => l.PeriodStart >= period.From.UtcDateTime && l.PeriodStart < period.To.UtcDateTime).Select(Entry).ToList();
        var metrics = OeeCalculator.Calculate(buckets.ScheduledMinutes(period.From, period.To), inside, ideal);
        var oee = metrics.Availability * metrics.Performance * metrics.Quality;
        return new OeePeriodDto
        {
            From = period.From,
            To = period.To,
            ScheduledMinutes = metrics.ScheduledMinutes,
            PlannedProductionMinutes = metrics.PlannedProductionMinutes,
            UnplannedDowntimeMinutes = metrics.UnplannedDowntimeMinutes,
            OperatingMinutes = metrics.OperatingMinutes,
            GoodUnits = metrics.GoodUnits,
            ScrapUnits = metrics.ScrapUnits,
            ReworkUnits = metrics.ReworkUnits,
            TotalUnits = Math.Round(metrics.GoodUnits + metrics.ScrapUnits + metrics.ReworkUnits, 4, MidpointRounding.AwayFromZero),
            IdealCycleMinutesPerUnit = Math.Round(ideal, 6, MidpointRounding.AwayFromZero),
            Availability = metrics.Availability,
            Performance = metrics.Performance,
            Quality = metrics.Quality,
            Oee = Math.Round(oee, 6, MidpointRounding.AwayFromZero),
            AvailabilityPercent = Percent(metrics.Availability),
            PerformancePercent = Percent(metrics.Performance),
            QualityPercent = Percent(metrics.Quality),
            OeePercent = Percent(oee),
        };
    }

    private async Task<OeeReportDto> HandleCoreAsync(GetOeeReportQuery request, CancellationToken cancellationToken)
    {
        var machine = Guid.TryParse(request.MachineCenterId, out var machineId)
            ? await machines.GetByIdAsync(machineId, cancellationToken).ConfigureAwait(false)
            : null;
        var centerId = Guid.TryParse(request.WorkCenterId, out var parsed) ? parsed : machine?.WorkCenterId ?? Guid.Empty;
        var center = await centers.GetByIdAsync(centerId, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var from = OeePeriod.Parse(request.From)!.Value;
        var to = OeePeriod.Parse(request.To)!.Value;
        var (start, end) = (from.UtcDateTime, to.UtcDateTime);
        var filter = machine?.Id;
        var rows = (await logs.ListAsync(l => l.WorkCenterId == centerId && l.PeriodStart >= start && l.PeriodStart < end, cancellationToken).ConfigureAwait(false))
            .Where(l => filter is null || l.MachineId == filter)
            .ToList();
        var peers = await machines.ListAsync(m => m.WorkCenterId == centerId, cancellationToken).ConfigureAwait(false);
        var ideal = await IdealCycleAsync(centerId, machine, peers, cancellationToken).ConfigureAwait(false);
        var buckets = await BucketsAsync(center, cancellationToken).ConfigureAwait(false);
        var fallback = request.WithSeries ? "daily" : "custom_range";
        var granularity = string.IsNullOrEmpty(request.Granularity) ? fallback : request.Granularity;
        var whole = Figures(buckets, rows, (from, to), ideal);
        var entries = rows.ConvertAll(Entry);
        return new OeeReportDto
        {
            WorkCenterId = center.Id,
            MachineCenterId = machine?.Id,
            From = from,
            To = to,
            Granularity = granularity,
            Summary = new OeeMetricsDto(whole),
            TargetsPercent = new OeeTargetsDto
            {
                Oee = center.OeeTargetPercent,
                Availability = center.AvailabilityTargetPercent,
                Performance = center.PerformanceTargetPercent,
                Quality = center.QualityTargetPercent,
            },
            MeetsTarget = whole.OeePercent >= (double)center.OeeTargetPercent,
            GapToTargetPercent = Math.Round(whole.OeePercent - (double)center.OeeTargetPercent, 2, MidpointRounding.AwayFromZero),
            SixBigLosses = OeeCalculator.SixBigLosses(entries, ideal)
                .ToDictionary(p => p.Key, p => new OeeLossDto { Minutes = p.Value, Factor = OeeCalculator.FactorOf(p.Key) }, StringComparer.Ordinal),
            Series = request.WithSeries ? [.. buckets.Split(from, to, granularity).Select(b => Figures(buckets, rows, b, ideal))] : null,
            Machines = [.. peers.Where(m => filter is null || m.Id == filter).OrderBy(m => m.MachineCode, StringComparer.Ordinal).Select(Telemetry)],
        };
    }

    private OeeMachineDto Telemetry(ManufacturingMachine machine) => new()
    {
        MachineCenterId = machine.Id,
        MachineCode = machine.MachineCode,
        Industria40 = machine.IsIndustria40Enabled,
        Transizione50 = machine.IsTransizione50Enabled,
        TelemetryStatus = OeeCalculator.TelemetryStatus(machine.TelemetryLastSeenAt, clock.UtcNow),
        TelemetryLastSeenAt = machine.TelemetryLastSeenAt,
    };

    private async Task<double> IdealCycleAsync(Guid centerId, ManufacturingMachine? machine, IReadOnlyList<ManufacturingMachine> peers, CancellationToken cancellationToken)
    {
        if (machine?.IdealCycleTimeSecondsPerUnit is > 0m and var own)
        {
            return (double)own / 60d;
        }

        var cycles = machine is null ? peers.Where(m => m.IdealCycleTimeSecondsPerUnit > 0m).Select(m => (double)m.IdealCycleTimeSecondsPerUnit!.Value).ToList() : [];
        if (cycles.Count > 0)
        {
            return cycles.Average() / 60d;
        }

        var runs = (await operations.ListAsync(o => o.WorkCenterId == centerId, cancellationToken).ConfigureAwait(false))
            .Where(o => o.RunTimeMinutesPerUnit > 0m)
            .Select(o => (double)o.RunTimeMinutesPerUnit)
            .ToList();
        return runs.Count > 0 ? runs.Average() : 0d;
    }

    private async Task<OeeBuckets> BucketsAsync(ManufacturingWorkCenter center, CancellationToken cancellationToken)
    {
        if (center.WorkingCalendarId is not { } id || await calendars.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } calendar)
        {
            return new OeeBuckets(calendar: null, TimeZoneInfo.Utc);
        }

        var resolver = await calendarStore.ResolverAsync(calendar, cancellationToken).ConfigureAwait(false);
        return new OeeBuckets(resolver, TimeZoneInfo.FindSystemTimeZoneById(calendar.Timezone));
    }
}
