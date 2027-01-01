// <copyright file="UpdateTenantMemberCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using FluentValidation;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Validates <see cref="UpdateTenantMemberCommand"/>.
/// </summary>
public sealed class UpdateTenantMemberCommandValidator : AbstractValidator<UpdateTenantMemberCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateTenantMemberCommandValidator"/> class.
    /// </summary>
    public UpdateTenantMemberCommandValidator()
    {
        _ = RuleFor(c => c.UserId).NotEmpty();
        _ = RuleFor(c => c.Role).Must(r => r is null || AdminAccessCatalog.Roles.Contains(r, StringComparer.Ordinal)).WithMessage("The selected role is invalid.");
        _ = RuleFor(c => c.CustomRoleId).Empty().WithMessage("Custom roles are assigned in the role settings.");
    }
}
