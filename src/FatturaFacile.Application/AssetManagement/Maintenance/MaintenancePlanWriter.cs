// <copyright file="MaintenancePlanWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Copies the validated fields onto a plan and computes its next due date and meter (Laravel "fillPlan").</summary>
/// <param name="meters">The meter readings.</param>
/// <param name="clock">The clock.</param>
public sealed class MaintenancePlanWriter(AssetMeterLookup meters, IDateTimeProvider clock)
{
    /// <summary>Fills a plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="fields">The fields sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FillAsync(MaintenancePlan plan, PlanFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(fields);
        return FillCoreAsync(plan, fields, cancellationToken);
    }

    private static void CopyDetails(MaintenancePlan plan, PlanFields fields)
    {
        plan.AssetId = fields.AssetId.Or(plan.AssetId);
        plan.AssetClassId = fields.AssetClassId.Or(plan.AssetClassId);
        plan.Name = fields.Name.Or(plan.Name) ?? plan.Name;
        plan.MaintenanceType = fields.MaintenanceType.Or(plan.MaintenanceType) ?? "preventive";
        plan.TriggerType = fields.TriggerType.Or(plan.TriggerType) ?? "time";
        plan.MeterCode = fields.MeterCode.Or(plan.MeterCode);
        plan.LeadTimeDays = fields.LeadTimeDays.Or(plan.LeadTimeDays) ?? 0;
        plan.FrequencyDays = fields.FrequencyDays.Value ?? plan.FrequencyDays;
        plan.EstimatedDurationHours = fields.EstimatedDurationHours.Or(plan.EstimatedDurationHours);
        plan.EstimatedCost = fields.EstimatedCost.Or(plan.EstimatedCost);
        plan.MeterIntervalUnits = fields.MeterIntervalUnits.Or(plan.MeterIntervalUnits);
        if (fields.Checklist.HasValue)
        {
            plan.ChecklistJson = fields.Checklist.Value is { } items ? JsonSerializer.Serialize(items) : null;
        }
    }

    private async Task FillCoreAsync(MaintenancePlan plan, PlanFields fields, CancellationToken cancellationToken)
    {
        CopyDetails(plan, fields);
        if (fields.NextDueDate.HasValue || plan.NextDueDate is null)
        {
            plan.NextDueDate = fields.NextDueDate.Value ?? DateOnly.FromDateTime(clock.UtcNow).AddDays(plan.FrequencyDays);
        }

        var recompute = plan.NextDueMeter is null || fields.MeterIntervalUnits.HasValue;
        if (!string.Equals(plan.TriggerType, "time", StringComparison.Ordinal) && plan.MeterIntervalUnits is { } interval && recompute)
        {
            var latest = plan.AssetId is { } assetId
                ? await meters.LatestAsync(assetId, plan.MeterCode ?? string.Empty, cancellationToken).ConfigureAwait(false)
                : null;
            plan.LastMeterReading = latest;
            plan.NextDueMeter = AssetFormat.Round2((latest ?? 0m) + interval);
        }
    }
}
