// <copyright file="TriageMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="TriageMessageCommand"/>.</summary>
public sealed class TriageMessageCommandValidator : AbstractValidator<TriageMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TriageMessageCommandValidator"/> class.</summary>
    public TriageMessageCommandValidator()
    {
        _ = RuleFor(c => c.TriageStatus)
            .Must(v => v is not null && CertifiedMailVocabulary.TriageStatuses.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected triage status is invalid.").OverridePropertyName("triage_status");
    }
}
