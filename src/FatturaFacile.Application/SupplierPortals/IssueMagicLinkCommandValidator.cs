// <copyright file="IssueMagicLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="IssueMagicLinkCommand"/>.</summary>
public sealed class IssueMagicLinkCommandValidator : AbstractValidator<IssueMagicLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IssueMagicLinkCommandValidator"/> class.</summary>
    public IssueMagicLinkCommandValidator()
    {
        _ = RuleFor(c => c.SupplierId).NotEmpty();
        _ = RuleFor(c => c.Purpose).Must(p => SupplierPortalVocabulary.LinkPurposes.Contains(p, StringComparer.Ordinal));
        _ = RuleFor(c => c.SubjectId).NotNull().When(c => !string.Equals(c.Purpose, SupplierPortalVocabulary.LoginPurpose, StringComparison.Ordinal));
        _ = RuleFor(c => c.Email).EmailAddress().MaximumLength(190);
    }
}
