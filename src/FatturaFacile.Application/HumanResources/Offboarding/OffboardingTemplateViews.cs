// <copyright file="OffboardingTemplateViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The shape in which offboarding templates are shown.</summary>
public static class OffboardingTemplateViews
{
    /// <summary>Shows a template.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The template as the API shows it.</returns>
    public static OnboardingTemplateDto TemplateOf(OnboardingTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new OnboardingTemplateDto
        {
            Id = template.Id,
            Kind = template.Kind,
            Name = template.Name,
            Tasks = OnboardingTemplateTasks.Read(template.Tasks),
            CreatedAt = template.CreatedAt,
        };
    }
}
