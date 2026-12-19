// <copyright file="RecruitingEmailTemplateViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The shape in which the recruiting e-mail templates are shown.</summary>
public static class RecruitingEmailTemplateViews
{
    /// <summary>Shows a template the company wrote.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The template as the API shows it.</returns>
    public static RecruitingEmailTemplateDto StoredOf(RecruitingEmailTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new RecruitingEmailTemplateDto
        {
            Stage = template.Stage,
            Locale = template.Locale,
            Subject = template.Subject,
            Body = template.Body,
            IsEnabled = template.IsEnabled,
            IsDefault = false,
        };
    }

    /// <summary>Shows the default template of a stage and a locale.</summary>
    /// <param name="stage">The stage.</param>
    /// <param name="locale">The locale.</param>
    /// <param name="isEnabled">Whether the company has the stage switched on.</param>
    /// <returns>The default template.</returns>
    public static RecruitingEmailTemplateDto DefaultOf(string stage, string locale, bool isEnabled)
    {
        var (subject, body) = RecruitingDefaults.EmailTemplate(stage, locale);
        return new RecruitingEmailTemplateDto { Stage = stage, Locale = locale, Subject = subject, Body = body, IsEnabled = isEnabled, IsDefault = true };
    }
}
