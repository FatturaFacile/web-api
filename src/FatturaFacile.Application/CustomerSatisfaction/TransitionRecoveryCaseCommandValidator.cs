// <copyright file="TransitionRecoveryCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FluentValidation;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The rules of a status change.
/// </summary>
public sealed class TransitionRecoveryCaseCommandValidator : AbstractValidator<TransitionRecoveryCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionRecoveryCaseCommandValidator"/> class.</summary>
    public TransitionRecoveryCaseCommandValidator()
    {
        _ = RuleFor(c => c.Status).NotEmpty().Must(v => v is not null && SurveyVocabulary.RecoveryStatuses.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("status");
        _ = RuleFor(c => c.RootCauseCode).MaximumLength(DetractorRecoveryCase.RootCauseMaxLength).OverridePropertyName("root_cause_code");
        _ = RuleFor(c => c.ResolutionSummary).MaximumLength(DetractorRecoveryCase.SummaryMaxLength).OverridePropertyName("resolution_summary");
    }
}
