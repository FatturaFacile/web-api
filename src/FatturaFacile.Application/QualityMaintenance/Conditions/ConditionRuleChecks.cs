// <copyright file="ConditionRuleChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>The shape rules of a condition rule.</summary>
public static partial class ConditionRuleChecks
{
    private const decimal MaxThreshold = 999_999_999_999m;

    [GeneratedRegex("^[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex CodePattern { get; }

    /// <summary>Checks the fields of a condition rule.</summary>
    /// <param name="failures">The failures found so far.</param>
    /// <param name="fields">The fields sent.</param>
    /// <param name="creating">Whether a rule is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, ConditionRuleFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", fields.Name, required, 200);
        ContractRules.Text(failures, "parameter_code", fields.ParameterCode, required, 60);
        if (fields.ParameterCode.Value is { Length: > 0 } code && !CodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, "parameter_code", "The parameter code field format is invalid.");
        }

        ContractRules.Text(failures, "unit", fields.Unit, Presence.Optional, 20);
        ContractRules.OneOf(failures, "direction", fields.Direction, required, QmcConditionEvaluator.Directions);
        _ = ContractRules.Filled(failures, "warning_threshold", fields.WarningThreshold, required);
        _ = ContractRules.Filled(failures, "critical_threshold", fields.CriticalThreshold, required);
        AssetRules.DecimalPlaces(failures, "warning_threshold", fields.WarningThreshold, 6, -MaxThreshold, MaxThreshold);
        AssetRules.DecimalPlaces(failures, "critical_threshold", fields.CriticalThreshold, 6, -MaxThreshold, MaxThreshold);
        ClmValidation.Whole(failures, "cooldown_hours", fields.CooldownHours, Presence.Optional, 0, 8760);
    }
}
