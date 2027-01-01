// <copyright file="CreateTenantInvitationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Validates <see cref="CreateTenantInvitationCommand"/>.
/// </summary>
public sealed class CreateTenantInvitationCommandValidator : AbstractValidator<CreateTenantInvitationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTenantInvitationCommandValidator"/> class.
    /// </summary>
    public CreateTenantInvitationCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.Role)
            .Must(r => r is null || (!string.Equals(r, TenantRoles.Owner, StringComparison.Ordinal) && AdminAccessCatalog.Roles.Contains(r, StringComparer.Ordinal)))
            .WithMessage("The selected role is invalid.");
        _ = RuleFor(c => c.CustomRoleId).Empty().WithMessage("Custom roles cannot be given by invitation.");
        _ = RuleFor(c => c.TeamIds).Empty().WithMessage("Teams cannot be given by invitation.");
    }
}
