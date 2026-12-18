// <copyright file="OnboardingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>The errors of the onboarding templates and checklists.</summary>
public static class OnboardingErrors
{
    /// <summary>The template name is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TemplateNameExists() =>
        new("hr_onboarding_template_name_exists", "name", "Another onboarding template already uses this name.");

    /// <summary>The task does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TaskNotFound() => new("hr_onboarding_task_not_found", "Onboarding task not found.", parameters: null);
}
