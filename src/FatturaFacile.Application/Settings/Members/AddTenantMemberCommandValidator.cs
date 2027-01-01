// <copyright file="AddTenantMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using FluentValidation;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Validates <see cref="AddTenantMemberCommand"/>.
/// </summary>
public sealed class AddTenantMemberCommandValidator : AbstractValidator<AddTenantMemberCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddTenantMemberCommandValidator"/> class.
    /// </summary>
    public AddTenantMemberCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.Role).Must(r => r is null || AdminAccessCatalog.Roles.Contains(r, StringComparer.Ordinal)).WithMessage("The selected role is invalid.");
        _ = RuleFor(c => c.CustomRoleId).Empty().WithMessage("Custom roles are assigned in the role settings.");
    }
}
