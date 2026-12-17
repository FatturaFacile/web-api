// <copyright file="WorkCenterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>The rules of the work center forms.</summary>
public static class WorkCenterRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the work center is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkCenterFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        var kept = creating ? Presence.Optional : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "work_center_code", body.WorkCenterCode, required, 50);
        ContractRules.Text(failures, "name", body.Name, required, 200);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 5000);
        ContractRules.Text(failures, "department_code", body.DepartmentCode, Presence.Optional, 50);
        ContractRules.Amount(failures, "capacity_hours_per_day", body.CapacityHoursPerDay, kept, 0m, 24m);
        ContractRules.Amount(failures, "efficiency_rate", body.EfficiencyRate, kept, 0m, 200m, minExclusive: true);
        ContractRules.Amount(failures, "availability_rate", body.AvailabilityRate, kept, 0m, 100m, minExclusive: true);
        ContractRules.Amount(failures, "hourly_cost_rate", body.HourlyCostRate, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "hourly_overhead_rate", body.HourlyOverheadRate, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "hourly_setup_cost_rate", body.HourlySetupCostRate, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "hourly_machine_run_cost_rate", body.HourlyMachineRunCostRate, kept, 0m, MasterDataRules.MaxAmount);
        ContractRules.Amount(failures, "oee_target_percent", body.OeeTargetPercent, kept, 0m, 100m);
        ContractRules.Amount(failures, "availability_target_percent", body.AvailabilityTargetPercent, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, "performance_target_percent", body.PerformanceTargetPercent, Presence.Optional, 0m, 100m);
        ContractRules.Amount(failures, "quality_target_percent", body.QualityTargetPercent, Presence.Optional, 0m, 100m);
        ContractRules.OneOf(failures, "status", body.Status, kept, ManufacturingVocabulary.WorkCenterStatuses);
        MasterDataRules.Range(failures, "parallel_capacity_units", body.ParallelCapacityUnits, kept, 1, 1000);
        MasterDataRules.Range(failures, "default_queue_wait_minutes", body.DefaultQueueWaitMinutes, kept, 0, 9_999_999);
        MasterDataRules.Range(failures, "default_move_time_minutes", body.DefaultMoveTimeMinutes, kept, 0, 9_999_999);
        if (body.CurrencyCode.HasValue && !(body.CurrencyCode.Value is { Length: 3 } currency && currency.All(char.IsAsciiLetter)))
        {
            MasterDataRules.Invalid(failures, "currency_code");
        }

        if (body.AlternateWorkCenterIds.Value is { } alternates
            && (alternates.Count > 20
                || alternates.Any(a => !Guid.TryParse(a, out _))
                || alternates.ToHashSet(StringComparer.OrdinalIgnoreCase).Count != alternates.Count))
        {
            MasterDataRules.Invalid(failures, "alternate_work_center_ids");
        }
    }

    /// <summary>Writes the sent fields on a work center.</summary>
    /// <param name="center">The work center.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(ManufacturingWorkCenter center, WorkCenterFields body)
    {
        ArgumentNullException.ThrowIfNull(center);
        ArgumentNullException.ThrowIfNull(body);
        center.WorkCenterCode = body.WorkCenterCode.Or(center.WorkCenterCode) ?? center.WorkCenterCode;
        center.Name = body.Name.Or(center.Name) ?? center.Name;
        center.Description = body.Description.Or(center.Description);
        center.DepartmentCode = body.DepartmentCode.Or(center.DepartmentCode);
        center.CapacityHoursPerDay = MasterDataRules.Round(body.CapacityHoursPerDay.Or(center.CapacityHoursPerDay) ?? center.CapacityHoursPerDay);
        center.EfficiencyRate = MasterDataRules.Round(body.EfficiencyRate.Or(center.EfficiencyRate) ?? center.EfficiencyRate);
        center.AvailabilityRate = MasterDataRules.Round(body.AvailabilityRate.Or(center.AvailabilityRate) ?? center.AvailabilityRate);
        center.HourlyCostRate = MasterDataRules.Round(body.HourlyCostRate.Or(center.HourlyCostRate) ?? center.HourlyCostRate);
        center.HourlyOverheadRate = MasterDataRules.Round(body.HourlyOverheadRate.Or(center.HourlyOverheadRate) ?? center.HourlyOverheadRate);
        center.HourlySetupCostRate = MasterDataRules.Round(body.HourlySetupCostRate.Or(center.HourlySetupCostRate) ?? center.HourlySetupCostRate);
        center.HourlyMachineRunCostRate = MasterDataRules.Round(body.HourlyMachineRunCostRate.Or(center.HourlyMachineRunCostRate) ?? center.HourlyMachineRunCostRate);
        center.OeeTargetPercent = MasterDataRules.Round(body.OeeTargetPercent.Or(center.OeeTargetPercent) ?? center.OeeTargetPercent);
        center.AvailabilityTargetPercent = body.AvailabilityTargetPercent.Or(center.AvailabilityTargetPercent);
        center.PerformanceTargetPercent = body.PerformanceTargetPercent.Or(center.PerformanceTargetPercent);
        center.QualityTargetPercent = body.QualityTargetPercent.Or(center.QualityTargetPercent);
        center.Status = body.Status.Or(center.Status) ?? center.Status;
        center.WarehouseId = body.WarehouseId.Or(center.WarehouseId);
        center.CostCenterId = body.CostCenterId.Or(center.CostCenterId);
        center.ParentWorkCenterId = body.ParentWorkCenterId.Or(center.ParentWorkCenterId);
        center.WorkingCalendarId = body.WorkingCalendarId.Or(center.WorkingCalendarId);
        center.ParallelCapacityUnits = body.ParallelCapacityUnits.Or(center.ParallelCapacityUnits) ?? center.ParallelCapacityUnits;
        center.CurrencyCode = body.CurrencyCode.Or(center.CurrencyCode)?.ToUpperInvariant() ?? center.CurrencyCode;
        center.DefaultQueueWaitMinutes = body.DefaultQueueWaitMinutes.Or(center.DefaultQueueWaitMinutes) ?? center.DefaultQueueWaitMinutes;
        center.DefaultMoveTimeMinutes = body.DefaultMoveTimeMinutes.Or(center.DefaultMoveTimeMinutes) ?? center.DefaultMoveTimeMinutes;
        if (body.AlternateWorkCenterIds.HasValue)
        {
            center.AlternateWorkCenterIds = [.. (body.AlternateWorkCenterIds.Value ?? []).Select(Guid.Parse)];
        }
    }
}
