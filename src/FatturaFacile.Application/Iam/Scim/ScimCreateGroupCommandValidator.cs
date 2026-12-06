// <copyright file="ScimCreateGroupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Validates <see cref="ScimCreateGroupCommand"/>.
/// </summary>
public sealed class ScimCreateGroupCommandValidator : AbstractValidator<ScimCreateGroupCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScimCreateGroupCommandValidator"/> class.
    /// </summary>
    public ScimCreateGroupCommandValidator()
    {
        _ = RuleFor(r => r.DisplayName).NotEmpty().MaximumLength(255).OverridePropertyName("displayName");
    }
}
