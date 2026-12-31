// <copyright file="SaveOnboardingAnswersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the answers.</summary>
public sealed class SaveOnboardingAnswersCommandValidator : AbstractValidator<SaveOnboardingAnswersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveOnboardingAnswersCommandValidator"/> class.</summary>
    public SaveOnboardingAnswersCommandValidator()
    {
        _ = RuleFor(c => c.Answers).NotEmpty().Must(a => a is null || a.Count <= 200).OverridePropertyName("answers");
        _ = RuleForEach(c => c.Answers).NotNull().OverridePropertyName("answers");
        _ = RuleForEach(c => c.Answers)
            .ChildRules(a => _ = a.RuleFor(x => x.QuestionId).NotEmpty().OverridePropertyName("question_id"))
            .OverridePropertyName("answers");
    }
}
