// <copyright file="RegisterPasskeyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Validates <see cref="RegisterPasskeyCommand"/>.
/// </summary>
public sealed class RegisterPasskeyCommandValidator : AbstractValidator<RegisterPasskeyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegisterPasskeyCommandValidator"/> class.
    /// </summary>
    public RegisterPasskeyCommandValidator()
    {
        _ = RuleFor(r => r.CeremonyId).NotNull().NotEqual(Guid.Empty).OverridePropertyName("ceremony_id");
        _ = RuleFor(r => r.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(r => r.Credential)
            .Must(PasskeyCredentialShape.IsValid)
            .WithMessage("The credential field must contain an id and a response.")
            .OverridePropertyName("credential");
    }
}
