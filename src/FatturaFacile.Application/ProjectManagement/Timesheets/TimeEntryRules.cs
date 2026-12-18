// <copyright file="TimeEntryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The field rules of entries, timers and rate cards.</summary>
public static class TimeEntryRules
{
    private const decimal MaxRate = 99999m;

    /// <summary>Checks the fields of a new entry or of a change.</summary>
    /// <param name="failures">The failures collected.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="presence">Whether day and hours are required.</param>
    /// <param name="today">The current day.</param>
    public static void Entry(ICollection<ValidationFailure> failures, TimeEntryFields fields, Presence presence, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (ContractRules.Filled(failures, "work_date", fields.WorkDate, presence) && fields.WorkDate.Value > today)
        {
            ContractRules.Add(failures, "work_date", "The work date field must be a date before or equal to today.");
        }

        ContractRules.Amount(failures, "hours_worked", fields.HoursWorked, presence, 0m, 24m, minExclusive: true);
        ContractRules.Amount(failures, "overtime_hours", fields.OvertimeHours, Presence.Optional, 0m, 24m);
        ContractRules.Amount(failures, "custom_cost_rate", fields.CustomCostRate, Presence.Optional, 0m, MaxRate);
        ContractRules.Amount(failures, "custom_charge_rate", fields.CustomChargeRate, Presence.Optional, 0m, MaxRate);
        ContractRules.Text(failures, "role", fields.Role, Presence.Optional, 100);
        ContractRules.Text(failures, "work_summary", fields.WorkSummary, Presence.Optional, 2000);
    }

    /// <summary>Checks the fields of a timer start.</summary>
    /// <param name="failures">The failures collected.</param>
    /// <param name="command">The command.</param>
    public static void Timer(ICollection<ValidationFailure> failures, StartTimerCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        _ = ContractRules.Filled(failures, "project_id", command.ProjectId, Presence.Required);
        _ = ContractRules.Filled(failures, "is_billable", command.IsBillable, Presence.Required);
        ContractRules.Text(failures, "activity_type_code", command.ActivityTypeCode, Presence.Required, 40);
        ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
    }

    /// <summary>Checks the fields of a rate card.</summary>
    /// <param name="failures">The failures collected.</param>
    /// <param name="command">The command.</param>
    public static void RateCard(ICollection<ValidationFailure> failures, CreateRateCardCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (command.UserId.Value is null && string.IsNullOrWhiteSpace(command.Role.Value))
        {
            ContractRules.Add(failures, "role", "The role field is required when user id is not present.");
        }

        ContractRules.Text(failures, "role", command.Role, Presence.Optional, 100);
        ContractRules.Amount(failures, "cost_rate", command.CostRate, Presence.Required, 0m, MaxRate);
        ContractRules.Amount(failures, "bill_rate", command.BillRate, Presence.Required, 0m, MaxRate);
        if (command.ValidFrom.Value is { } from && command.ValidTo.Value is { } to && to < from)
        {
            ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
        }
    }
}
