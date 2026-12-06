// <copyright file="AcceptInvitationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Validates <see cref="AcceptInvitationCommand"/> (the Laravel "sometimes" rules: the fields are optional but valid
/// when present).
/// </summary>
public sealed class AcceptInvitationCommandValidator : AbstractValidator<AcceptInvitationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AcceptInvitationCommandValidator"/> class.
    /// </summary>
    public AcceptInvitationCommandValidator()
    {
        _ = RuleFor(r => r.Token).NotEmpty().MaximumLength(255).OverridePropertyName("token");
        _ = RuleFor(r => r.Name).MinimumLength(2).MaximumLength(250).When(r => r.Name is not null).OverridePropertyName("name");
        _ = RuleFor(r => r.Password).NotEmpty().MaximumLength(256).When(r => r.Password is not null).OverridePropertyName("password");
        _ = RuleFor(r => r.PasswordConfirmation)
            .Equal(r => r.Password)
            .WithMessage("The password confirmation does not match.")
            .When(r => r.Password is not null)
            .OverridePropertyName("password");
    }
}
