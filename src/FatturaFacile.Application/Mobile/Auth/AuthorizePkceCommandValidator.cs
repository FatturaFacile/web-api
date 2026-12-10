// <copyright file="AuthorizePkceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Validates <see cref="AuthorizePkceCommand"/>.
/// </summary>
public sealed class AuthorizePkceCommandValidator : AbstractValidator<AuthorizePkceCommand>
{
    /// <summary>The method of the code challenge the flow accepts.</summary>
    public const string ChallengeMethod = "S256";

    /// <summary>Initializes a new instance of the <see cref="AuthorizePkceCommandValidator"/> class.</summary>
    public AuthorizePkceCommandValidator()
    {
        _ = RuleFor(c => c.Email)
            .NotEmpty()
            .WithMessage("The email field is required.");
        _ = RuleFor(c => c.Password)
            .NotEmpty()
            .WithMessage("The password field is required.");
        _ = RuleFor(c => c.CodeChallenge)
            .NotEmpty()
            .WithMessage("The code challenge field is required.")
            .OverridePropertyName("code_challenge");
        _ = RuleFor(c => c.CodeChallenge)
            .MinimumLength(43)
            .WithMessage("The code challenge field must be at least 43 characters.")
            .MaximumLength(128)
            .WithMessage("The code challenge field must not be greater than 128 characters.")
            .When(c => !string.IsNullOrEmpty(c.CodeChallenge))
            .OverridePropertyName("code_challenge");
        _ = RuleFor(c => c.CodeChallengeMethod)
            .NotEmpty()
            .WithMessage("The code challenge method field is required.")
            .OverridePropertyName("code_challenge_method");
        _ = RuleFor(c => c.CodeChallengeMethod)
            .Equal(ChallengeMethod)
            .WithMessage("The selected code challenge method is invalid.")
            .When(c => !string.IsNullOrEmpty(c.CodeChallengeMethod))
            .OverridePropertyName("code_challenge_method");
    }
}
