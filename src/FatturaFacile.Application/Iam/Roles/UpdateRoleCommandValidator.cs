// <copyright file="UpdateRoleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Validates <see cref="UpdateRoleCommand"/>.</summary>
public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRoleCommandValidator"/> class.
    /// </summary>
    public UpdateRoleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).Must(n => n is null || !string.IsNullOrWhiteSpace(n)).WithMessage("The name cannot be empty.").MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.Description).MaximumLength(1000).OverridePropertyName("description");
        _ = RuleForEach(c => c.Input.Permissions).NotEmpty().MaximumLength(120).OverridePropertyName("permissions");
    }
}
