// <copyright file="SaveUserTenantAccessCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="SaveUserTenantAccessCommand"/>: the module names and levels are checked against the catalogue by the handler.
/// </summary>
public sealed class SaveUserTenantAccessCommandValidator : AbstractValidator<SaveUserTenantAccessCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUserTenantAccessCommandValidator"/> class.
    /// </summary>
    public SaveUserTenantAccessCommandValidator()
    {
        _ = RuleFor(c => c.Role.Value)
            .Must(role => role is not null && AdminAccessCatalog.Roles.Contains(role, StringComparer.Ordinal))
            .WithMessage("The selected role is invalid.")
            .When(c => c.Role.HasValue)
            .OverridePropertyName("role");
        _ = RuleFor(c => c.CustomRoleId.Value)
            .Null()
            .WithMessage("The selected custom role id is invalid.")
            .When(c => c.CustomRoleId.HasValue)
            .OverridePropertyName("custom_role_id");
        _ = RuleFor(c => c.Modules.Value)
            .NotNull()
            .WithMessage("The modules field must be an array.")
            .When(c => c.Modules.HasValue)
            .OverridePropertyName("modules");
    }
}
