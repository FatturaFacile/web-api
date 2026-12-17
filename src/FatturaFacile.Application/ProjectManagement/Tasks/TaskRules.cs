// <copyright file="TaskRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>The validation of the fields of a task.</summary>
public static class TaskRules
{
    /// <summary>Checks the fields shared by creation and change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the task is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, TaskFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "title", fields.Title, required, 255);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 5000);
        ContractRules.Text(failures, "wbs_code", fields.WbsCode, Presence.Optional, 50);
        ContractRules.OneOf(failures, "status", fields.Status, Presence.Optional, PrjVocabulary.TaskStatuses);
        ContractRules.OneOf(failures, "priority", fields.Priority, Presence.Optional, PrjVocabulary.Priorities);
        ContractRules.WholeNumber(failures, "sort_order", fields.SortOrder, Presence.Optional, 0);
        ContractRules.Amount(failures, "estimated_hours", fields.EstimatedHours, Presence.Optional, 0m, 999_999m);
        _ = ContractRules.Filled(failures, "planned_start_date", fields.PlannedStartDate, required);
        _ = ContractRules.Filled(failures, "planned_end_date", fields.PlannedEndDate, required);
        ClmValidation.NotBefore(failures, "planned_end_date", fields.PlannedEndDate.Value, fields.PlannedStartDate.Value, "planned_start_date");
    }
}
