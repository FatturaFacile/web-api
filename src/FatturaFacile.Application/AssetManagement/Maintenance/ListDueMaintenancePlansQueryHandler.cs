// <copyright file="ListDueMaintenancePlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Handles <see cref="ListDueMaintenancePlansQuery"/>: the active asset plans whose date (less the lead time) has come or whose
/// latest reading reached the next due meter.
/// </summary>
/// <param name="plans">The plans.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDueMaintenancePlansQueryHandler(
    IRepository<MaintenancePlan> plans,
    IRepository<AssetMeterReading> readings,
    IQueryExecutor executor,
    IDateTimeProvider clock,
    IMapper mapper) : IRequestHandler<ListDueMaintenancePlansQuery, IReadOnlyList<MaintenancePlanDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<MaintenancePlanDto>> Handle(ListDueMaintenancePlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsDue(MaintenancePlan plan, DateOnly day, Dictionary<(Guid Asset, string Meter), decimal> latest)
    {
        var byTime = !string.Equals(plan.TriggerType, "meter", StringComparison.Ordinal)
            && plan.NextDueDate is { } due
            && due.AddDays(-plan.LeadTimeDays) <= day;
        var byMeter = !string.Equals(plan.TriggerType, "time", StringComparison.Ordinal)
            && plan.NextDueMeter is { } meter
            && latest.GetValueOrDefault((plan.AssetId!.Value, plan.MeterCode ?? string.Empty)) >= meter;
        return byTime || byMeter;
    }

    private async Task<IReadOnlyList<MaintenancePlanDto>> HandleCoreAsync(ListDueMaintenancePlansQuery request, CancellationToken cancellationToken)
    {
        var day = string.IsNullOrWhiteSpace(request.AsOf)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.Parse(request.AsOf, CultureInfo.InvariantCulture);
        var candidates = await executor.ToListAsync(
            plans.Query().Where(p => p.IsActive && p.AssetId != null).OrderBy(p => p.NextDueDate).Take(Limit),
            cancellationToken).ConfigureAwait(false);
        var assetIds = candidates.Where(p => p.NextDueMeter != null).Select(p => p.AssetId!.Value).Distinct().ToList();
        var latest = assetIds.Count == 0
            ? []
            : (await readings.ListAsync(r => assetIds.Contains(r.AssetId), cancellationToken).ConfigureAwait(false))
                .GroupBy(r => (r.AssetId, r.MeterCode))
                .ToDictionary(g => (Asset: g.Key.AssetId, Meter: g.Key.MeterCode), g => g.Max(r => r.ReadingValue));
        return [.. candidates.Where(p => IsDue(p, day, latest)).Select(mapper.Map<MaintenancePlanDto>)];
    }
}
