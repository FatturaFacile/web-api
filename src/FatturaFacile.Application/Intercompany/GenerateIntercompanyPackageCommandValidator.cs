// <copyright file="GenerateIntercompanyPackageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="GenerateIntercompanyPackageCommand"/>.
/// </summary>
public sealed class GenerateIntercompanyPackageCommandValidator : AbstractValidator<GenerateIntercompanyPackageCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateIntercompanyPackageCommandValidator"/> class.
    /// </summary>
    public GenerateIntercompanyPackageCommandValidator()
    {
        _ = RuleFor(c => c.Standard)
            .NotEmpty()
            .Must(v => IntercompanyVocabulary.Standards.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("standard");
    }
}
