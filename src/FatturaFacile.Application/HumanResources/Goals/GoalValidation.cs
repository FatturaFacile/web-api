// <copyright file="GoalValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>The field rules of the goal forms, worded like the Laravel form requests.</summary>
public static class GoalValidation
{
    /// <summary>The most key results a goal is created with.</summary>
    public const int MaximumKeyResults = 20;

    /// <summary>The highest absolute value of a key result.</summary>
    public const decimal MaximumValue = 99_999_999_999_999m;

    /// <summary>Checks the values of a key result.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="prefix">The prefix of the field names ("key_results.0.").</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="presence">Whether the metric and the target must be sent.</param>
    public static void CheckKeyResult(ICollection<ValidationFailure> failures, string prefix, GoalKeyResultFields fields, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, prefix + "metric", fields.Metric, presence, 180);
        ContractRules.Text(failures, prefix + "unit", fields.Unit, Presence.Optional, 30);
        ContractRules.Amount(failures, prefix + "start_value", fields.StartValue, Presence.Optional, -MaximumValue, MaximumValue);
        ContractRules.Amount(failures, prefix + "target_value", fields.TargetValue, presence, -MaximumValue, MaximumValue);
        ContractRules.Amount(failures, prefix + "current_value", fields.CurrentValue, Presence.Optional, -MaximumValue, MaximumValue);
    }

    /// <summary>Checks the values of a goal cycle.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="presence">Whether the name and the dates must be sent.</param>
    public static void CheckCycle(ICollection<ValidationFailure> failures, GoalCycleFields fields, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, presence, 120);
        _ = ContractRules.Filled(failures, "starts_on", fields.StartsOn, presence);
        if (ContractRules.Filled(failures, "ends_on", fields.EndsOn, presence) && fields.StartsOn.Or(fallback: null) is { } start && fields.EndsOn.Value!.Value < start)
        {
            ContractRules.Add(failures, "ends_on", "The ends on field must be a date after or equal to starts on.");
        }

        ContractRules.OneOf(failures, "status", fields.Status, Presence.RequiredWhenSent, GoalCycleStatuses.Writable);
    }

    /// <summary>Checks a field that is forbidden on a change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The names of the forbidden fields that were sent.</param>
    public static void CheckProhibited(ICollection<ValidationFailure> failures, IReadOnlyList<string> fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        foreach (var field in fields)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
        }
    }
}
