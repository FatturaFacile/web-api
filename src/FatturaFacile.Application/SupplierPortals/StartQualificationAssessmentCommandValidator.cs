// <copyright file="StartQualificationAssessmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="StartQualificationAssessmentCommand"/>.</summary>
public sealed class StartQualificationAssessmentCommandValidator : AbstractValidator<StartQualificationAssessmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartQualificationAssessmentCommandValidator"/> class.</summary>
    public StartQualificationAssessmentCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotEmpty();
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
        _ = RuleFor(c => c.Input.Scores).Must(s => s is null || s.Count <= 100).WithMessage("At most 100 scores.");
        _ = RuleForEach(c => c.Input.Scores).ChildRules(score =>
        {
            _ = score.RuleFor(s => s.CriterionId).NotEmpty();
            _ = score.RuleFor(s => s.Score).InclusiveBetween(0, 100);
            _ = score.RuleFor(s => s.Notes).MaximumLength(1000);
        });
    }
}
