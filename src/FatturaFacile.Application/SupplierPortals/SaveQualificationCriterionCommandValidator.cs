// <copyright file="SaveQualificationCriterionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SaveQualificationCriterionCommand"/>.</summary>
public sealed class SaveQualificationCriterionCommandValidator : AbstractValidator<SaveQualificationCriterionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveQualificationCriterionCommandValidator"/> class.</summary>
    public SaveQualificationCriterionCommandValidator()
    {
        _ = RuleFor(c => c.Input.Code).NotEmpty().When(c => c.Id is null);
        _ = RuleFor(c => c.Input.Name).NotEmpty().When(c => c.Id is null);
        _ = RuleFor(c => c.Input.Weight).NotNull().When(c => c.Id is null);
        _ = RuleFor(c => c.Input.Code).MaximumLength(40).Matches("^[A-Z0-9_]+$").When(c => !string.IsNullOrEmpty(c.Input.Code));
        _ = RuleFor(c => c.Input.Name).MaximumLength(150);
        _ = RuleFor(c => c.Input.Description).MaximumLength(2000);
        _ = RuleFor(c => c.Input.Weight).GreaterThan(0).LessThanOrEqualTo(1000);
        _ = RuleFor(c => c.Input.MaxScore).InclusiveBetween(1, 100);
        _ = RuleFor(c => c.Input.SortOrder).InclusiveBetween(0, 65000);
    }
}
