// <copyright file="ReviewSupplierDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ReviewSupplierDocumentCommand"/>.</summary>
public sealed class ReviewSupplierDocumentCommandValidator : AbstractValidator<ReviewSupplierDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviewSupplierDocumentCommandValidator"/> class.</summary>
    public ReviewSupplierDocumentCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => !c.Accept);
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
        _ = RuleFor(c => c.ReviewerNotes).MaximumLength(2000);
    }
}
