// <copyright file="CompleteOAuthCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="CompleteOAuthCommand"/>.</summary>
public sealed class CompleteOAuthCommandValidator : AbstractValidator<CompleteOAuthCommand>
{
    /// <summary>The longest authorisation code.</summary>
    public const int CodeMaxLength = 4096;

    /// <summary>The longest state.</summary>
    public const int StateMaxLength = 255;

    /// <summary>Initializes a new instance of the <see cref="CompleteOAuthCommandValidator"/> class.</summary>
    public CompleteOAuthCommandValidator()
    {
        _ = RuleFor(c => c.Input.Purpose).Must(OAuthPurposes.IsValid).WithMessage("The purpose must be workspace or identity.").OverridePropertyName("purpose");
        _ = RuleFor(c => c.Input.Code).NotEmpty().MaximumLength(CodeMaxLength).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.State).NotEmpty().MaximumLength(StateMaxLength).OverridePropertyName("state");
    }
}
