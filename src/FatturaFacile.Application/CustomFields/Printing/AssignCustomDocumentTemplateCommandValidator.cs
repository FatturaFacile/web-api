// <copyright file="AssignCustomDocumentTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Validates <see cref="AssignCustomDocumentTemplateCommand"/>.</summary>
public sealed class AssignCustomDocumentTemplateCommandValidator : CustomFieldValidator<AssignCustomDocumentTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignCustomDocumentTemplateCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public AssignCustomDocumentTemplateCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("document_type", c => CustomFieldCatalogs.DocumentTypes.Contains(c.DocumentType, StringComparer.Ordinal) ? null : "in");
    }
}
