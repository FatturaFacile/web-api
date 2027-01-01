// <copyright file="SubmitPortalDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SubmitPortalDocumentCommand"/>.</summary>
public sealed class SubmitPortalDocumentCommandValidator : AbstractValidator<SubmitPortalDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitPortalDocumentCommandValidator"/> class.</summary>
    public SubmitPortalDocumentCommandValidator()
    {
        _ = RuleFor(c => c.Document.RequirementId).NotEmpty();
        _ = RuleFor(c => c.Document.Reference).MaximumLength(100);
        _ = RuleFor(c => c.Document.Notes).MaximumLength(2000);
    }
}
