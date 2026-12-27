// <copyright file="CloneRoleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="CloneRoleCommand"/>.</summary>
public sealed class CloneRoleCommandValidator : AbstractValidator<CloneRoleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloneRoleCommandValidator"/> class.
    /// </summary>
    public CloneRoleCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
    }
}
