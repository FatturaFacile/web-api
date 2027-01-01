// <copyright file="ListVendorRatingSnapshotsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListVendorRatingSnapshotsQuery"/>.</summary>
public sealed class ListVendorRatingSnapshotsQueryValidator : AbstractValidator<ListVendorRatingSnapshotsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListVendorRatingSnapshotsQueryValidator"/> class.</summary>
    public ListVendorRatingSnapshotsQueryValidator()
    {
        _ = RuleFor(q => q.Trigger).Must(t => string.IsNullOrEmpty(t) || VendorRatingVocabulary.Triggers.Contains(t, StringComparer.Ordinal));
        _ = RuleFor(q => q.To).Must((q, to) => to is null || q.From is null || to >= q.From);
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100);
    }
}
