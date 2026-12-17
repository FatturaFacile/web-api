// <copyright file="TimesheetRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The format rules of timesheet requests.</summary>
public static class TimesheetRules
{
    private const int MaxRangeDays = 93;

    /// <summary>Checks the grid.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Matrix(ICollection<ValidationFailure> failures, SaveMatrixCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        Week(failures, "week_iso", command.WeekIso.Value);
        if (command.HasRows.Value != true)
        {
            ContractRules.Add(failures, "rows", "The rows field must be present.");
        }

        if (command.Rows.Count > 200)
        {
            ContractRules.Add(failures, "rows", "The rows field must not have more than 200 items.");
        }

        for (var index = 0; index < command.Rows.Count; index++)
        {
            var row = command.Rows[index];
            var at = string.Create(CultureInfo.InvariantCulture, $"rows.{index}.");
            _ = ContractRules.Filled(failures, at + "project_id", row.ProjectId, Presence.Required);
            _ = ContractRules.Filled(failures, at + "is_billable", row.IsBillable, Presence.Required);
            ContractRules.Text(failures, at + "activity_type_code", row.ActivityTypeCode, Presence.Optional, 40);
            if (row.Cells.Count > 7)
            {
                ContractRules.Add(failures, at + "cells", "A row cannot have more than 7 cells.");
            }

            foreach (var cell in row.Cells)
            {
                var field = at + "cells." + cell.Date + ".";
                OptionalDate(failures, at + "cells", cell.Date);
                ContractRules.Amount(failures, field + "hours", cell.Hours, Presence.Required, 0m, 24m);
                ContractRules.Text(failures, field + "description", cell.Description, Presence.Optional, 2000);
            }
        }
    }

    /// <summary>Checks a submission.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Submit(ICollection<ValidationFailure> failures, SubmitWeekCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        Week(failures, "week_iso", command.WeekIso.Value);
        ContractRules.Text(failures, "discrepancy_note", command.DiscrepancyNote, Presence.Optional, 1000);
    }

    /// <summary>Checks an ISO week.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The week.</param>
    public static void Week(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!IsoWeek.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an ISO week such as 2026-W49.");
        }
    }

    /// <summary>Checks a date that may be left out.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The date.</param>
    public static void OptionalDate(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !TryDate(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format Y-m-d.");
        }
    }

    /// <summary>Checks a range of days.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    public static void Range(ICollection<ValidationFailure> failures, string? from, string? to)
    {
        var valid = TryDate(from, out var first);
        if (!valid)
        {
            ContractRules.Add(failures, "from", "The from field must match the format Y-m-d.");
        }

        if (!TryDate(to, out var last))
        {
            ContractRules.Add(failures, "to", "The to field must match the format Y-m-d.");
        }
        else if (valid && (last < first || last.DayNumber - first.DayNumber > MaxRangeDays))
        {
            ContractRules.Add(failures, "to", "The to field must be within 93 days after from.");
        }
    }

    /// <summary>Checks the items to approve.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="ids">The items.</param>
    /// <param name="max">The most items.</param>
    public static void Selection(ICollection<ValidationFailure> failures, string field, IReadOnlyList<Guid> ids, int max)
    {
        ArgumentNullException.ThrowIfNull(ids);
        if (ids.Count == 0 || ids.Count > max || new HashSet<Guid>(ids).Count != ids.Count)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must list 1 to {max} different ids."));
        }
    }

    /// <summary>Checks the reason of a rejection.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="reason">The reason.</param>
    public static void RejectionReason(ICollection<ValidationFailure> failures, Optional<string?> reason)
    {
        ContractRules.Text(failures, "reason", reason, Presence.Required, 1000);
        if (reason.Value is { Length: > 0 and < 3 })
        {
            ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
        }
    }

    private static bool TryDate(string? value, out DateOnly date) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
