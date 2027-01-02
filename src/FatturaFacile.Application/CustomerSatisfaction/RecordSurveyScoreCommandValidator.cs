// <copyright file="RecordSurveyScoreCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The rules of a public score.
/// </summary>
public sealed class RecordSurveyScoreCommandValidator : AbstractValidator<RecordSurveyScoreCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordSurveyScoreCommandValidator"/> class.</summary>
    public RecordSurveyScoreCommandValidator()
    {
        _ = RuleFor(c => c.Score).NotNull().InclusiveBetween(0, 10).OverridePropertyName("score");
        _ = RuleFor(c => c.SubmittedVia).Must(v => v is null || SurveyVocabulary.SubmittedVia.Contains(v, StringComparer.Ordinal)).OverridePropertyName("submitted_via");
    }
}
