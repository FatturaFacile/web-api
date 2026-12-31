// <copyright file="PreviewCustomPrintTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Validates <see cref="PreviewCustomPrintTemplateQuery"/>.</summary>
public sealed class PreviewCustomPrintTemplateQueryValidator : CustomFieldValidator<PreviewCustomPrintTemplateQuery>
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];
    private static readonly string[] Formats = ["pdf", "html"];

    /// <summary>Initializes a new instance of the <see cref="PreviewCustomPrintTemplateQueryValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public PreviewCustomPrintTemplateQueryValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("document_type", c => c.DocumentType is null ? "required" : null);
        Check("document_type", c => c.DocumentType is null || CustomFieldCatalogs.DocumentTypes.Contains(c.DocumentType, StringComparer.Ordinal) ? null : "in");
        Check("template", c => c.Template is null && c.TemplateId is null ? "required_without" : null);
        Check("template_id", c => c.Template is null && c.TemplateId is null ? "required_without" : null);
        Check("locale", c => c.Locale is null || Locales.Contains(c.Locale, StringComparer.Ordinal) ? null : "in");
        Check("format", c => c.Format is null || Formats.Contains(c.Format, StringComparer.Ordinal) ? null : "in");

        // The designer also previews a template that has no block yet.
        CheckEach(c => c.Template is { } template
            ? PrintTemplateRules.Check(template, "template.", requireName: false).Where(f => f is not ("template.blocks", "required"))
            : []);
    }
}
