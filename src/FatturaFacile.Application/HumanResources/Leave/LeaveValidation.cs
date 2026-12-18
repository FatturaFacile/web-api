// <copyright file="LeaveValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The field rules of the leave commands.</summary>
public static class LeaveValidation
{
    /// <summary>The longest period a calendar covers, in days.</summary>
    public const int MaxPeriodDays = 366;

    private const decimal MaxHours = 9999m;

    private static readonly string[] EmploymentTypes = ["full_time", "part_time", "contractor", "apprentice", "seasonal"];

    /// <summary>Checks the values of a leave type.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="creating">Whether the type is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, LeaveTypeFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, presence, 60);
        ContractRules.Text(failures, "name", fields.Name, presence, 150);
        ContractRules.OneOf(failures, "category", fields.Category, presence, LeaveCategories.All);
        Hours(failures, "annual_entitlement_hours", fields.AnnualEntitlementHours, presence);
        Hours(failures, "max_carryover_hours", fields.MaxCarryoverHours, Presence.Optional);
        ContractRules.OneOf(failures, "accrual_frequency", fields.AccrualFrequency, Presence.Optional, LeaveAccrualFrequencies.ForTypes);
    }

    /// <summary>Checks the values of an accrual policy.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The values.</param>
    /// <param name="creating">Whether the policy is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, LeaveAccrualPolicyFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        _ = ContractRules.Filled(failures, "leave_type_id", fields.LeaveTypeId, presence);
        ContractRules.Text(failures, "code", fields.Code, presence, 40);
        ContractRules.Text(failures, "name", fields.Name, presence, 150);
        ContractRules.OneOf(failures, "employment_type", fields.EmploymentType, Presence.Optional, EmploymentTypes);
        Hours(failures, "annual_entitlement_hours", fields.AnnualEntitlementHours, presence);
        ContractRules.OneOf(failures, "accrual_frequency", fields.AccrualFrequency, Presence.Optional, LeaveAccrualFrequencies.ForPolicies);
        Hours(failures, "max_balance_hours", fields.MaxBalanceHours, Presence.Optional);
        Hours(failures, "max_carryover_hours", fields.MaxCarryoverHours, Presence.Optional);
        _ = ContractRules.Filled(failures, "valid_from", fields.ValidFrom, presence);
        ContractRules.Text(failures, "source_reference", fields.SourceReference, Presence.Optional, 500);
        if (fields.ValidFrom.Or(fallback: null) is { } from && fields.ValidTo.Or(fallback: null) is { } to && to < from)
        {
            ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
        }
    }

    /// <summary>Checks that a number of hours has at most two decimals and lies in a range.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Hours(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence, decimal min = 0m, decimal max = MaxHours)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ContractRules.Amount(failures, field, value, presence, min, max);
        if (value.Or(fallback: null) is { } hours && decimal.Round(hours, 2, MidpointRounding.AwayFromZero) != hours)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must have 0-2 decimal places.");
        }
    }
}
