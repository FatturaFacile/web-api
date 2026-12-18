// <copyright file="CreateOnboardingTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Validates <see cref="CreateOnboardingTemplateCommand"/>.</summary>
public sealed class CreateOnboardingTemplateCommandValidator : AbstractValidator<CreateOnboardingTemplateCommand>
{
    /// <summary>The most tasks of a template.</summary>
    public const int MaximumTasks = 200;

    /// <summary>The earliest due day, relative to the start.</summary>
    public const int MinimumDueAfterDays = -90;

    /// <summary>The latest due day, relative to the start.</summary>
    public const int MaximumDueAfterDays = 365;

    /// <summary>Initializes a new instance of the <see cref="CreateOnboardingTemplateCommandValidator"/> class.</summary>
    public CreateOnboardingTemplateCommandValidator()
    {
        this.Check<CreateOnboardingTemplateCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.Required, 120);
            var tasks = command.Tasks.Or(fallback: null);
            if (tasks is null)
            {
                ContractRules.Add(failures, "tasks", "The tasks field is required.");
                return;
            }

            if (tasks.Count is 0 or > MaximumTasks)
            {
                ContractRules.Add(failures, "tasks", tasks.Count == 0 ? "The tasks field is required." : $"The tasks field must not have more than {MaximumTasks} items.");
            }

            for (var index = 0; index < tasks.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"tasks.{index}.");
                ContractRules.Text(failures, prefix + "title", tasks[index].Title, Presence.Required, 180);
                TimeRulesValidation.Whole(failures, prefix + "due_after_days", tasks[index].DueAfterDays, Presence.Optional, MinimumDueAfterDays, MaximumDueAfterDays);
            }
        });
    }
}
