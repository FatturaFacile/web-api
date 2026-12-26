// <copyright file="ImportCustomPrintTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Validates <see cref="ImportCustomPrintTemplateCommand"/>.</summary>
public sealed class ImportCustomPrintTemplateCommandValidator : CustomFieldValidator<ImportCustomPrintTemplateCommand>
{
    private static readonly string[] Strategies = ["skip", "rename", "replace"];

    /// <summary>Initializes a new instance of the <see cref="ImportCustomPrintTemplateCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public ImportCustomPrintTemplateCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("envelope", c => c.Envelope is null ? "required" : null);
        Check("strategy", c => c.Strategy is null || Strategies.Contains(c.Strategy, StringComparer.Ordinal) ? null : "in");
    }
}
