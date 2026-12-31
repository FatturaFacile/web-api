// <copyright file="BuildOAuthAuthorizeUrlCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="BuildOAuthAuthorizeUrlCommand"/>.</summary>
public sealed class BuildOAuthAuthorizeUrlCommandValidator : AbstractValidator<BuildOAuthAuthorizeUrlCommand>
{
    /// <summary>Initializes a new instance of the <see cref="BuildOAuthAuthorizeUrlCommandValidator"/> class.</summary>
    public BuildOAuthAuthorizeUrlCommandValidator()
    {
        _ = RuleFor(c => c.Purpose).Must(OAuthPurposes.IsValid).WithMessage("The purpose must be workspace or identity.").OverridePropertyName("purpose");
    }
}
