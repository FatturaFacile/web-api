// <copyright file="CmmsPlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>The input rules of a maintenance plan.</summary>
public static class CmmsPlanRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="required">Whether the mandatory fields must be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, CmmsPlanFields fields, Presence required)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "code", fields.Code, required, 60);
        ContractRules.Text(failures, "name", fields.Name, required, 200);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 5000);
        ContractRules.OneOf(failures, "trigger_type", fields.TriggerType, required, CmmsPlanVocabulary.Triggers);
        ContractRules.OneOf(failures, "time_unit", fields.TimeUnit, Presence.Optional, CmmsPlanVocabulary.TimeUnits);
        ContractRules.OneOf(failures, "priority", fields.Priority, Presence.RequiredWhenSent, CmmsPlanVocabulary.Priorities);
        ContractRules.Text(failures, "safety_instructions", fields.SafetyInstructions, Presence.Optional, 5000);
        ContractRules.Text(failures, "loto_procedure", fields.LotoProcedure, Presence.Optional, 5000);
        Range(failures, "time_interval", fields.TimeInterval.Value, 1, 3650);
        Range(failures, "advance_notice_days", fields.AdvanceNoticeDays.Value, 0, 365);
        Range(failures, "tolerance_days", fields.ToleranceDays.Value, 0, 365);
        Range(failures, "estimated_duration_minutes", fields.EstimatedDurationMinutes.Value, 1, 100000);
        ContractRules.Amount(failures, "usage_interval", fields.UsageInterval, Presence.Optional, 0m, 1_000_000_000m, minExclusive: true);
        if (fields.RequiredSkills.Value is { } skills && (skills.Count > 50 || skills.Any(x => x.Length > 120)))
        {
            ContractRules.Add(failures, "required_skills", "The required skills field takes at most 50 items of 120 characters.");
        }

        CheckTasks(failures, fields.Tasks.Value);
        CheckParts(failures, fields.Parts.Value);
    }

    private static void Range(ICollection<ValidationFailure> failures, string field, int? value, int min, int max)
    {
        if (value < min || value > max)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }

    private static void CheckTasks(ICollection<ValidationFailure> failures, IReadOnlyList<CmmsPlanTaskInput>? tasks)
    {
        if (tasks is null)
        {
            return;
        }

        if (tasks.Count > 200)
        {
            ContractRules.Add(failures, "tasks", "The tasks field must not have more than 200 items.");
        }

        for (var index = 0; index < tasks.Count; index++)
        {
            var task = tasks[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
            ContractRules.Text(failures, prefix + "title", new(task.Title), Presence.Required, 255);
            ContractRules.Text(failures, prefix + "description", new(task.Description), Presence.Optional, 2000);
            ContractRules.OneOf(failures, prefix + "task_type", new(task.TaskType), Presence.Required, CmmsPlanVocabulary.TaskTypes);
            ContractRules.Text(failures, prefix + "unit", new(task.Unit), Presence.Optional, 30);
            if (task.MaxValue < task.MinValue)
            {
                ContractRules.Add(failures, prefix + "max_value", "The max value must not be less than the min value.");
            }
        }
    }

    private static void CheckParts(ICollection<ValidationFailure> failures, IReadOnlyList<CmmsPlanPartInput>? parts)
    {
        if (parts is null)
        {
            return;
        }

        if (parts.Count > 200)
        {
            ContractRules.Add(failures, "parts", "The parts field must not have more than 200 items.");
        }

        for (var index = 0; index < parts.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"parts.{index}.");
            if (parts[index].ProductId is null)
            {
                ContractRules.Add(failures, prefix + "product_id", "The product field is required.");
            }

            ContractRules.Amount(failures, prefix + "quantity", new(parts[index].Quantity), Presence.Optional, 0m, 1_000_000m, minExclusive: true);
        }
    }
}
