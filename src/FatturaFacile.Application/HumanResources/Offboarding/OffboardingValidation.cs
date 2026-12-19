// <copyright file="OffboardingValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The field rules of the offboarding template forms, worded like the Laravel form request.</summary>
public static class OffboardingValidation
{
    /// <summary>Checks the values of an offboarding template.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="presence">Whether the name and the tasks must be sent.</param>
    public static void Check(ICollection<ValidationFailure> failures, OffboardingTemplateFields fields, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, presence, 120);
        if (!fields.Tasks.HasValue && presence != Presence.Required)
        {
            return;
        }

        var tasks = fields.Tasks.Or(fallback: null);
        if (tasks is null || tasks.Count == 0)
        {
            ContractRules.Add(failures, "tasks", "The tasks field is required.");
            return;
        }

        if (tasks.Count > CreateOnboardingTemplateCommandValidator.MaximumTasks)
        {
            ContractRules.Add(failures, "tasks", string.Create(CultureInfo.InvariantCulture, $"The tasks field must not have more than {CreateOnboardingTemplateCommandValidator.MaximumTasks} items."));
        }

        for (var index = 0; index < tasks.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
            ContractRules.Text(failures, prefix + "title", tasks[index].Title, Presence.Required, 180);
            ContractRules.OneOf(failures, prefix + "code", tasks[index].Code, Presence.Optional, OffboardingTaskCodes.All);
            TimeRulesValidation.Whole(
                failures,
                prefix + "due_after_days",
                tasks[index].DueAfterDays,
                Presence.Optional,
                CreateOnboardingTemplateCommandValidator.MinimumDueAfterDays,
                CreateOnboardingTemplateCommandValidator.MaximumDueAfterDays);
        }
    }

    /// <summary>Turns the tasks that were sent into the tasks that are stored.</summary>
    /// <param name="inputs">The tasks as they were sent.</param>
    /// <returns>The tasks.</returns>
    public static IReadOnlyList<OnboardingTemplateTaskDto> TasksOf(IReadOnlyList<OffboardingTaskInput> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return [.. inputs.Select(x => new OnboardingTemplateTaskDto(x.Title.Value!.Trim(), x.DueAfterDays.Or(fallback: null), x.Code.Or(fallback: null)))];
    }
}
