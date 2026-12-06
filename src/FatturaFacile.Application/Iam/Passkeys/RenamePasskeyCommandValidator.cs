// <copyright file="RenamePasskeyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Validates <see cref="RenamePasskeyCommand"/>.
/// </summary>
public sealed class RenamePasskeyCommandValidator : AbstractValidator<RenamePasskeyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RenamePasskeyCommandValidator"/> class.
    /// </summary>
    public RenamePasskeyCommandValidator()
    {
        _ = RuleFor(r => r.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
    }
}
