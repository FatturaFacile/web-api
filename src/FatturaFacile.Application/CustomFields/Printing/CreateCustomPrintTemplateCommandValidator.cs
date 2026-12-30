// <copyright file="CreateCustomPrintTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Validates <see cref="CreateCustomPrintTemplateCommand"/>.</summary>
public sealed class CreateCustomPrintTemplateCommandValidator : CustomFieldValidator<CreateCustomPrintTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCustomPrintTemplateCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public CreateCustomPrintTemplateCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("document_type", c => c.Input.DocumentType.Value is null ? "required" : null);
        CheckEach(c => PrintTemplateRules.Check(c.Input, string.Empty, requireName: true));
    }
}
