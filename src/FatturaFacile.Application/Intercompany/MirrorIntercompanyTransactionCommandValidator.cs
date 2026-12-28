// <copyright file="MirrorIntercompanyTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="MirrorIntercompanyTransactionCommand"/>.
/// </summary>
public sealed class MirrorIntercompanyTransactionCommandValidator : AbstractValidator<MirrorIntercompanyTransactionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MirrorIntercompanyTransactionCommandValidator"/> class.
    /// </summary>
    public MirrorIntercompanyTransactionCommandValidator()
    {
        _ = RuleFor(c => c.Mode)
            .Must(v => v is null || IntercompanyVocabulary.MirrorModes.Contains(v, StringComparer.Ordinal)).WithMessage("The selected mode is invalid.")
            .OverridePropertyName("mode");
        _ = RuleFor(c => c.ExpectedVersion)
            .Must(v => v is null or >= 1).WithMessage("The expected version field must be at least 1.")
            .OverridePropertyName("expected_version");
    }
}
