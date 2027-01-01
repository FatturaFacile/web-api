// <copyright file="ListVendorRatingDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListVendorRatingDashboardQuery"/>.</summary>
public sealed class ListVendorRatingDashboardQueryValidator : AbstractValidator<ListVendorRatingDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListVendorRatingDashboardQueryValidator"/> class.</summary>
    public ListVendorRatingDashboardQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100);
        _ = RuleFor(q => q.Tier).Must(t => string.IsNullOrEmpty(t) || VendorRatingVocabulary.TierFilters.Contains(t, StringComparer.Ordinal));
        _ = RuleFor(q => q.MinScore).InclusiveBetween(0m, 100m);
        _ = RuleFor(q => q.MaxScore).InclusiveBetween(0m, 100m);
        _ = RuleFor(q => q.Sort).Must(s => string.IsNullOrEmpty(s) || VendorRatingVocabulary.SortFields.Contains(s, StringComparer.Ordinal));
        _ = RuleFor(q => q.Direction).Must(d => string.IsNullOrEmpty(d) || string.Equals(d, "asc", StringComparison.Ordinal) || string.Equals(d, "desc", StringComparison.Ordinal));
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100);
    }
}
