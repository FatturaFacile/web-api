// <copyright file="UpdateOrgUserCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="UpdateOrgUserCommand"/>.</summary>
public sealed class UpdateOrgUserCommandValidator : AbstractValidator<UpdateOrgUserCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOrgUserCommandValidator"/> class.</summary>
    public UpdateOrgUserCommandValidator()
    {
        _ = RuleFor(c => c.Input.Name).NotEmpty().MaximumLength(150).When(c => c.Input.Name is not null);
        _ = RuleFor(c => c.Input.OrgRole).Must(r => SupplierPortalVocabulary.OrgRoles.Contains(r, StringComparer.Ordinal)).When(c => c.Input.OrgRole is not null);
        _ = RuleFor(c => c.Input.Locale.Value).MaximumLength(5).When(c => c.Input.Locale.HasValue);
    }
}
