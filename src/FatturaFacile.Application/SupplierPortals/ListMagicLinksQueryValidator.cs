// <copyright file="ListMagicLinksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListMagicLinksQuery"/>.</summary>
public sealed class ListMagicLinksQueryValidator : AbstractValidator<ListMagicLinksQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMagicLinksQueryValidator"/> class.</summary>
    public ListMagicLinksQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || SupplierPortalVocabulary.IsOneOf(v, "active", "redeemed", "revoked", "expired"));
    }
}
