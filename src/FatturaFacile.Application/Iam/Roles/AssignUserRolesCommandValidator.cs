// <copyright file="AssignUserRolesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="AssignUserRolesCommand"/>.</summary>
public sealed class AssignUserRolesCommandValidator : AbstractValidator<AssignUserRolesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssignUserRolesCommandValidator"/> class.
    /// </summary>
    public AssignUserRolesCommandValidator()
    {
        _ = RuleFor(c => c.Input.RoleIds).NotEmpty().OverridePropertyName("role_ids");
        _ = RuleForEach(c => c.Input.RoleIds).NotEmpty().OverridePropertyName("role_ids");
    }
}
