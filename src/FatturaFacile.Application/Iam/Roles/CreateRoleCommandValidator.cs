// <copyright file="CreateRoleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="CreateRoleCommand"/>.</summary>
public sealed class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRoleCommandValidator"/> class.
    /// </summary>
    public CreateRoleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.Description).MaximumLength(1000).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.Permissions).NotNull().OverridePropertyName("permissions");
        _ = RuleForEach(c => c.Input.Permissions).NotEmpty().MaximumLength(120).OverridePropertyName("permissions");
    }
}
