// <copyright file="UpdateCustomPrintTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Validates <see cref="UpdateCustomPrintTemplateCommand"/>.</summary>
public sealed class UpdateCustomPrintTemplateCommandValidator : CustomFieldValidator<UpdateCustomPrintTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCustomPrintTemplateCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public UpdateCustomPrintTemplateCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("document_type", c => c.Input.DocumentType is { HasValue: true, Value: null } ? "required" : null);
        CheckEach(c => PrintTemplateRules.Check(c.Input, string.Empty, requireName: false));
    }
}
