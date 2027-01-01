// <copyright file="InviteSupplierOnboardingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="InviteSupplierOnboardingCommand"/>.</summary>
public sealed class InviteSupplierOnboardingCommandValidator : AbstractValidator<InviteSupplierOnboardingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InviteSupplierOnboardingCommandValidator"/> class.</summary>
    public InviteSupplierOnboardingCommandValidator()
    {
        _ = RuleFor(c => c.SupplierId).NotEmpty();
        _ = RuleFor(c => c.InvitationEmail).EmailAddress().MaximumLength(255);
        _ = RuleFor(c => c.Country).Must(v => SupplierPortalVocabulary.Countries.Contains(v, StringComparer.Ordinal));
    }
}
