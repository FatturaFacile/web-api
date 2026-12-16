// <copyright file="PlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>The rules shared by the creation and the change of a maintenance plan (Laravel "StoreMaintenancePlanRequest").</summary>
public static partial class PlanRules
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int CodeLimit = 60;
    private const int NameLimit = 200;
    private const int MeterCodeLimit = 40;
    private const int ChecklistLimit = 200;
    private const int ChecklistItemLimit = 500;

    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex MeterCodePattern { get; }

    /// <summary>Checks the shape of the fields.</summary>
    /// <param name="failures">The failures to fill.</param>
    /// <param name="fields">The form.</param>
    /// <param name="creating">Whether the plan is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, PlanFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, creating ? Presence.Required : Presence.RequiredWhenSent, NameLimit);
        ContractRules.Text(failures, "plan_code", fields.PlanCode, Presence.Optional, CodeLimit);
        ContractRules.OneOf(failures, "maintenance_type", fields.MaintenanceType, Presence.Optional, MaintenanceLookups.PlanTypes);
        ContractRules.OneOf(failures, "trigger_type", fields.TriggerType, Presence.Optional, MaintenanceLookups.TriggerTypes);
        ClmValidation.Whole(failures, "frequency_days", fields.FrequencyDays, Presence.Optional, 1, 3650);
        ClmValidation.Whole(failures, "lead_time_days", fields.LeadTimeDays, Presence.Optional, 0, 365);
        AssetRules.DecimalPlaces(failures, "meter_interval_units", fields.MeterIntervalUnits, 2, 0m, MaxMoney);
        AssetRules.DecimalPlaces(failures, "estimated_duration_hours", fields.EstimatedDurationHours, 2, 0m, MaxMoney);
        AssetRules.DecimalPlaces(failures, "estimated_cost", fields.EstimatedCost, 2, 0m, MaxMoney);
        if (creating && fields.AssetId.Value is null && fields.AssetClassId.Value is null)
        {
            ContractRules.Add(failures, "asset_id", "The asset id field is required when asset class id is not present.");
        }

        CheckMeter(failures, fields);
        CheckChecklist(failures, fields);
    }

    /// <summary>Checks the references of the form and the uniqueness of the code.</summary>
    /// <param name="failures">The failures to fill.</param>
    /// <param name="fields">The form.</param>
    /// <param name="planId">The plan being changed, if any.</param>
    /// <param name="assets">The assets.</param>
    /// <param name="classes">The asset classes.</param>
    /// <param name="plans">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckReferencesAsync(
        ICollection<ValidationFailure> failures,
        PlanFields fields,
        Guid? planId,
        IRepository<ManagedAsset> assets,
        IRepository<AssetClass> classes,
        IRepository<MaintenancePlan> plans,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(classes);
        ArgumentNullException.ThrowIfNull(plans);
        return CheckReferencesCoreAsync(failures, fields, planId, assets, classes, plans, cancellationToken);
    }

    private static async Task CheckReferencesCoreAsync(
        ICollection<ValidationFailure> failures,
        PlanFields fields,
        Guid? planId,
        IRepository<ManagedAsset> assets,
        IRepository<AssetClass> classes,
        IRepository<MaintenancePlan> plans,
        CancellationToken cancellationToken)
    {
        if (fields.AssetId.Value is { } asset && !await assets.AnyAsync(a => a.Id == asset, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "asset_id", "The selected asset id is invalid.");
        }

        if (fields.AssetClassId.Value is { } assetClass && !await classes.AnyAsync(c => c.Id == assetClass, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "asset_class_id", "The selected asset class id is invalid.");
        }

        if (fields.PlanCode.Value is { Length: > 0 and <= CodeLimit } code && await plans.AnyAsync(p => p.PlanCode == code && p.Id != planId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "plan_code", "The plan code has already been taken.");
        }
    }

    private static void CheckMeter(ICollection<ValidationFailure> failures, PlanFields fields)
    {
        var usesMeter = string.Equals(fields.TriggerType.Value, "meter", StringComparison.Ordinal) || string.Equals(fields.TriggerType.Value, "time_or_meter", StringComparison.Ordinal);
        ContractRules.Text(failures, "meter_code", fields.MeterCode, usesMeter ? Presence.Required : Presence.Optional, MeterCodeLimit);
        if (fields.MeterCode.Value is { Length: > 0 and <= MeterCodeLimit } code && !MeterCodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, "meter_code", "The meter code field format is invalid.");
        }

        if (usesMeter)
        {
            _ = ContractRules.Filled(failures, "meter_interval_units", fields.MeterIntervalUnits, Presence.Required);
        }
    }

    private static void CheckChecklist(ICollection<ValidationFailure> failures, PlanFields fields)
    {
        if (fields.Checklist.Value is not { } items)
        {
            return;
        }

        if (items.Count > ChecklistLimit)
        {
            ContractRules.Add(failures, "checklist", "The checklist field must not have more than 200 items.");
        }
        else if (items.Any(item => item.Length > ChecklistItemLimit))
        {
            ContractRules.Add(failures, "checklist", "The checklist entries must not be greater than 500 characters.");
        }
    }
}
