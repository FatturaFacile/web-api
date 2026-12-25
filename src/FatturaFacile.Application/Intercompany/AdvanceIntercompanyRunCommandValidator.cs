// <copyright file="AdvanceIntercompanyRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="AdvanceIntercompanyRunCommand"/>.
/// </summary>
public sealed class AdvanceIntercompanyRunCommandValidator : AbstractValidator<AdvanceIntercompanyRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdvanceIntercompanyRunCommandValidator"/> class.
    /// </summary>
    public AdvanceIntercompanyRunCommandValidator()
    {
        _ = RuleFor(c => c.To)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The to field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || IntercompanyVocabulary.RunStatuses.Contains(v, StringComparer.Ordinal)).WithMessage("The selected to is invalid.")
            .OverridePropertyName("to");
        _ = RuleFor(c => c.ExpectedVersion)
            .Must(v => v is not null).WithMessage("The expected version field is required.")
            .Must(v => v is null or >= 1).WithMessage("The expected version field must be at least 1.")
            .OverridePropertyName("expected_version");
    }
}
