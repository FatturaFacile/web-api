// <copyright file="PasskeyLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Validates <see cref="PasskeyLoginCommand"/>.
/// </summary>
public sealed class PasskeyLoginCommandValidator : AbstractValidator<PasskeyLoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PasskeyLoginCommandValidator"/> class.
    /// </summary>
    public PasskeyLoginCommandValidator()
    {
        _ = RuleFor(r => r.CeremonyId).NotNull().NotEqual(Guid.Empty).OverridePropertyName("ceremony_id");
        _ = RuleFor(r => r.Credential)
            .Must(PasskeyCredentialShape.IsValid)
            .WithMessage("The credential field must contain an id and a response.")
            .OverridePropertyName("credential");
    }
}
