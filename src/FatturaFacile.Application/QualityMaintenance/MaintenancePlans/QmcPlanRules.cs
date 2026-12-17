// <copyright file="QmcPlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>The rules shared by the creation and the change of a maintenance plan.</summary>
public static partial class QmcPlanRules
{
    private const decimal MaxMoney = 999_999_999_999m;

    [GeneratedRegex("^[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex CodePattern { get; }

    /// <summary>Checks the shape of the fields.</summary>
    /// <param name="failures">The failures to fill.</param>
    /// <param name="fields">The form.</param>
    /// <param name="creating">Whether the plan is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, QmcPlanFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, creating ? Presence.Required : Presence.RequiredWhenSent, 200);
        ContractRules.OneOf(failures, "maintenance_type", fields.MaintenanceType, Presence.Optional, MaintenanceLookups.PlanTypes);
        ContractRules.OneOf(failures, "strategy", fields.Strategy, Presence.Optional, QmcPlantVocabulary.Strategies);
        ContractRules.OneOf(failures, "trigger_type", fields.TriggerType, Presence.Optional, MaintenanceLookups.TriggerTypes);
        ContractRules.OneOf(failures, "recurrence_unit", fields.RecurrenceUnit, Presence.Optional, QmcPlantVocabulary.RecurrenceUnits);
        ClmValidation.Whole(failures, "recurrence_interval", fields.RecurrenceInterval, Presence.Optional, 1, 3650);
        ClmValidation.Whole(failures, "lead_time_days", fields.LeadTimeDays, Presence.Optional, 0, 365);
        AssetRules.DecimalPlaces(failures, "meter_interval_units", fields.MeterIntervalUnits, 2, 0m, MaxMoney, minExclusive: true);
        AssetRules.DecimalPlaces(failures, "estimated_duration_hours", fields.EstimatedDurationHours, 2, 0m, 99999m);
        AssetRules.DecimalPlaces(failures, "estimated_cost", fields.EstimatedCost, 2, 0m, MaxMoney);
        ContractRules.Text(failures, "safety_instructions", fields.SafetyInstructions, Presence.Optional, 10000);
        CheckMeter(failures, fields);
        CheckLists(failures, fields);
    }

    private static void CheckMeter(ICollection<ValidationFailure> failures, QmcPlanFields fields)
    {
        var usesMeter = string.Equals(fields.TriggerType.Value, "meter", StringComparison.Ordinal) || string.Equals(fields.TriggerType.Value, "time_or_meter", StringComparison.Ordinal);
        ContractRules.Text(failures, "meter_code", fields.MeterCode, usesMeter ? Presence.Required : Presence.Optional, 40);
        if (fields.MeterCode.Value is { Length: > 0 } code && !CodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, "meter_code", "The meter code field format is invalid.");
        }

        if (usesMeter)
        {
            _ = ContractRules.Filled(failures, "meter_interval_units", fields.MeterIntervalUnits, Presence.Required);
        }
    }

    private static void CheckLists(ICollection<ValidationFailure> failures, QmcPlanFields fields)
    {
        if (fields.RequiredSkills.Value is { } skills && (skills.Count > 50 || skills.Any(x => x.Length is 0 or > 120)))
        {
            ContractRules.Add(failures, "required_skills", "The required skills field must hold at most 50 entries of 1 to 120 characters.");
        }

        if (fields.Checklist.Value is { } items && (items.Count > 200 || items.Any(x => string.IsNullOrWhiteSpace(x.Title) || x.Title.Length > 250 || x.Sort < 0)))
        {
            ContractRules.Add(failures, "checklist", "The checklist field must hold at most 200 items with a title of at most 250 characters.");
        }
    }
}
