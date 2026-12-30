// <copyright file="SignAuthorizationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Validates <see cref="SignAuthorizationCommand"/>.</summary>
public sealed class SignAuthorizationCommandValidator : AbstractValidator<SignAuthorizationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SignAuthorizationCommandValidator"/> class.</summary>
    public SignAuthorizationCommandValidator()
    {
        _ = RuleFor(x => x.SignedName).NotEmpty().MinimumLength(3).MaximumLength(255).OverridePropertyName("signed_name");
    }
}
