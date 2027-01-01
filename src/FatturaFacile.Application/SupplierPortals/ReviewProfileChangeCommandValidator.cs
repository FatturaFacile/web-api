// <copyright file="ReviewProfileChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ReviewProfileChangeCommand"/>.</summary>
public sealed class ReviewProfileChangeCommandValidator : AbstractValidator<ReviewProfileChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviewProfileChangeCommandValidator"/> class.</summary>
    public ReviewProfileChangeCommandValidator()
    {
        _ = RuleFor(c => c.Reason).NotEmpty().When(c => !c.Approve);
        _ = RuleFor(c => c.Reason).MaximumLength(2000);
    }
}
