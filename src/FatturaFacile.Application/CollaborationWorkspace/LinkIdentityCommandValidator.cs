// <copyright file="LinkIdentityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="LinkIdentityCommand"/>.</summary>
public sealed class LinkIdentityCommandValidator : AbstractValidator<LinkIdentityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkIdentityCommandValidator"/> class.</summary>
    public LinkIdentityCommandValidator()
    {
        _ = RuleFor(c => c.Input.Platform).Must(p => WorkspacePlatforms.Parse(p) is not null).WithMessage("The platform must be teams, slack or google.").OverridePropertyName("platform");
        _ = RuleFor(c => c.Input.Code).NotEmpty().MaximumLength(CompleteOAuthCommandValidator.CodeMaxLength).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.State).NotEmpty().MaximumLength(CompleteOAuthCommandValidator.StateMaxLength).OverridePropertyName("state");
    }
}
