// <copyright file="RecordQualificationScoresCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RecordQualificationScoresCommand"/>.</summary>
public sealed class RecordQualificationScoresCommandValidator : AbstractValidator<RecordQualificationScoresCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordQualificationScoresCommandValidator"/> class.</summary>
    public RecordQualificationScoresCommandValidator()
    {
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
        _ = RuleFor(c => c.Input.Scores).NotEmpty();
        _ = RuleFor(c => c.Input.Scores).Must(s => s is null || s.Count <= 100).WithMessage("At most 100 scores.");
        _ = RuleForEach(c => c.Input.Scores).ChildRules(score =>
        {
            _ = score.RuleFor(s => s.CriterionId).NotEmpty();
            _ = score.RuleFor(s => s.Score).InclusiveBetween(0, 100);
            _ = score.RuleFor(s => s.Notes).MaximumLength(1000);
        });
    }
}
