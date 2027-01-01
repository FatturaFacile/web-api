// <copyright file="InvitePortalUserCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="InvitePortalUserCommand"/>.</summary>
public sealed class InvitePortalUserCommandValidator : AbstractValidator<InvitePortalUserCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InvitePortalUserCommandValidator"/> class.</summary>
    public InvitePortalUserCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.OrgRole).Must(r => SupplierPortalVocabulary.OrgRoles.Contains(r, StringComparer.Ordinal));
        _ = RuleFor(c => c.Locale).MaximumLength(5);
    }
}
