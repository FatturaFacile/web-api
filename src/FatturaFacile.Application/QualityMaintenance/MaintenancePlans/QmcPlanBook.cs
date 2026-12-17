// <copyright file="QmcPlanBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Describes maintenance plans with their extension, asset, meter and open work order.</summary>
/// <param name="extensions">The plan extensions.</param>
/// <param name="assets">The assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class QmcPlanBook(
    IRepository<QmcPlanExtension> extensions,
    IRepository<ManagedAsset> assets,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<AssetMeterReading> readings,
    ITenantCalendar calendar)
{
    /// <summary>Loads the extension of a plan.</summary>
    /// <param name="planId">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The extension, if any.</returns>
    public async Task<QmcPlanExtension?> ExtensionAsync(Guid planId, CancellationToken cancellationToken)
    {
        var rows = await extensions.ListAsync(x => x.PlanId == planId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    /// <summary>Describes one plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<QmcMaintenancePlanDto> DescribeAsync(MaintenancePlan plan, CancellationToken cancellationToken) =>
        (await DescribeAsync([plan], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes plans.</summary>
    /// <param name="plans">The plans.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the order given.</returns>
    public Task<IReadOnlyList<QmcMaintenancePlanDto>> DescribeAsync(IReadOnlyList<MaintenancePlan> plans, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plans);
        return DescribeCoreAsync(plans, cancellationToken);
    }

    private static QmcMaintenancePlanDto Describe(MaintenancePlan plan, QmcPlanExtension? extension, ManagedAsset? asset, decimal? meter, bool open, DateOnly today)
    {
        var usesTime = !string.Equals(plan.TriggerType, "meter", StringComparison.Ordinal);
        var usesMeter = !string.Equals(plan.TriggerType, "time", StringComparison.Ordinal);
        var timeDue = usesTime && plan.NextDueDate is { } due && due.AddDays(-plan.LeadTimeDays) <= today;
        var meterDue = usesMeter && plan.NextDueMeter is { } next && meter is { } current && current >= next;
        string? reason = null;
        if (timeDue)
        {
            reason = "time";
        }
        else if (meterDue)
        {
            reason = "meter";
        }

        var fallback = string.Equals(plan.MaintenanceType, QmcPlantVocabulary.Predictive, StringComparison.Ordinal) ? QmcPlantVocabulary.Predictive : QmcPlantVocabulary.Preventive;
        return new QmcMaintenancePlanDto
        {
            Id = plan.Id,
            PlanCode = plan.PlanCode,
            Name = plan.Name,
            AssetId = plan.AssetId,
            AssetCode = asset?.AssetNumber,
            AssetName = asset?.Name,
            MaintenanceType = plan.MaintenanceType,
            Strategy = extension?.Strategy ?? fallback,
            TriggerType = plan.TriggerType,
            RecurrenceUnit = extension?.RecurrenceUnit ?? QmcPlantVocabulary.CustomUnit,
            RecurrenceInterval = extension?.RecurrenceInterval ?? Math.Max(1, plan.FrequencyDays),
            FrequencyDays = plan.FrequencyDays,
            LeadTimeDays = plan.LeadTimeDays,
            MeterCode = plan.MeterCode,
            MeterIntervalUnits = AssetFormat.OptionalMoney(plan.MeterIntervalUnits),
            LastMeterReading = AssetFormat.OptionalMoney(plan.LastMeterReading),
            NextDueMeter = AssetFormat.OptionalMoney(plan.NextDueMeter),
            CurrentMeter = AssetFormat.OptionalMoney(meter),
            LastExecutedDate = plan.LastExecutedDate,
            NextDueDate = plan.NextDueDate,
            DaysToDue = plan.NextDueDate is { } date ? date.DayNumber - today.DayNumber : null,
            IsDue = timeDue || meterDue,
            DueReason = reason,
            HasOpenWorkOrder = open,
            EstimatedDurationHours = AssetFormat.OptionalMoney(plan.EstimatedDurationHours),
            EstimatedCost = AssetFormat.OptionalMoney(plan.EstimatedCost),
            IsActive = plan.IsActive,
            Checklist = QmcChecklist.Read(plan.ChecklistJson),
            SafetyInstructions = extension?.SafetyInstructions,
            LotoRequired = extension?.LotoRequired ?? false,
            RequiredSkills = extension?.RequiredSkills is { } skills ? JsonSerializer.Deserialize<List<string>>(skills)! : [],
        };
    }

    private async Task<IReadOnlyList<QmcMaintenancePlanDto>> DescribeCoreAsync(IReadOnlyList<MaintenancePlan> plans, CancellationToken cancellationToken)
    {
        var ids = plans.Select(x => x.Id).ToList();
        var assetIds = plans.Where(x => x.AssetId is not null).Select(x => x.AssetId!.Value).Distinct().ToList();
        var extensionByPlan = (await extensions.ListAsync(x => ids.Contains(x.PlanId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.PlanId);
        var assetById = (await assets.ListAsync(x => assetIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var meterRows = await readings.ListAsync(x => assetIds.Contains(x.AssetId), cancellationToken).ConfigureAwait(false);
        var statuses = MaintenanceStatuses.Open;
        var openOrders = await orders.ListAsync(x => x.PlanId != null && ids.Contains(x.PlanId.Value) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var openPlans = openOrders.Select(x => x.PlanId!.Value).ToHashSet();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var described = plans.Select(plan => Describe(
            plan,
            extensionByPlan.GetValueOrDefault(plan.Id),
            plan.AssetId is { } asset ? assetById.GetValueOrDefault(asset) : null,
            meterRows.Where(x => x.AssetId == plan.AssetId && string.Equals(x.MeterCode, plan.MeterCode, StringComparison.Ordinal)).Max(x => (decimal?)x.ReadingValue),
            openPlans.Contains(plan.Id),
            today));
        return [.. described];
    }
}
