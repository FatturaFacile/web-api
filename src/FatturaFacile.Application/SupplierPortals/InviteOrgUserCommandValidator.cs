// <copyright file="InviteOrgUserCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="InviteOrgUserCommand"/>.</summary>
public sealed class InviteOrgUserCommandValidator : AbstractValidator<InviteOrgUserCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InviteOrgUserCommandValidator"/> class.</summary>
    public InviteOrgUserCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Input.Email).NotEmpty().EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.Input.OrgRole).Must(r => SupplierPortalVocabulary.OrgRoles.Contains(r, StringComparer.Ordinal));
        _ = RuleFor(c => c.Input.Locale).MaximumLength(5);
    }
}
