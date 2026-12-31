// <copyright file="ReplyTemplateViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Builds the views of the reply templates.</summary>
public static class ReplyTemplateViews
{
    /// <summary>Gets the placeholders a template can use.</summary>
    public static IReadOnlyList<string> Variables { get; } = ["case_number", "protocol", "entity_name", "authority", "date", "amount", "company_name"];

    /// <summary>The view of a template.</summary>
    /// <param name="template">The template.</param>
    /// <returns>The view.</returns>
    public static ReplyTemplateDto ToView(CertifiedReplyTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new ReplyTemplateDto
        {
            Id = template.Id,
            Code = template.Code,
            Jurisdiction = template.Jurisdiction,
            Locale = template.Locale,
            Name = template.Name,
            SubjectTemplate = template.SubjectTemplate,
            BodyTemplate = template.BodyTemplate,
            ApplicableCategories = CertifiedMailJson.ReadList(template.ApplicableCategories),
            Variables = Variables,
            IsActive = template.IsActive,
            IsSystem = template.IsSystem,
        };
    }
}
