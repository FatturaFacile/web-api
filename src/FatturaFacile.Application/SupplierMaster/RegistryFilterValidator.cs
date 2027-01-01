// <copyright file="RegistryFilterValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the registry filter.</summary>
public sealed class RegistryFilterValidator : AbstractValidator<RegistryFilter>
{
    private static readonly string[] SortColumns = ["company_name", "supplier_code", "rating_score", "qualification_status", "created_at"];

    /// <summary>Initializes a new instance of the <see cref="RegistryFilterValidator"/> class.</summary>
    public RegistryFilterValidator()
    {
        _ = RuleFor(f => f.Country).Must(c => c is null || SupplierMasterRules.Countries.Contains(c, StringComparer.Ordinal)).OverridePropertyName("country");
        _ = RuleFor(f => f.QualificationStatus).Must(s => s is null || MasterStatusMap.MasterStatuses.Contains(s, StringComparer.Ordinal)).OverridePropertyName("qualification_status");
        _ = RuleFor(f => f.RatingTier).Must(t => t is null || SupplierRatings.IsValid(t)).OverridePropertyName("rating_tier");
        _ = RuleFor(f => f.Certification).Must(c => c is null || string.Equals(c, "expiring", StringComparison.Ordinal) || string.Equals(c, "expired", StringComparison.Ordinal)).OverridePropertyName("certification");
        _ = RuleFor(f => f.Search).MaximumLength(100).OverridePropertyName("search");
        _ = RuleFor(f => f.Sort).Must(s => s is null || SortColumns.Contains(s, StringComparer.Ordinal)).OverridePropertyName("sort");
        _ = RuleFor(f => f.Direction).Must(d => d is null || string.Equals(d, "asc", StringComparison.Ordinal) || string.Equals(d, "desc", StringComparison.Ordinal)).OverridePropertyName("direction");
    }
}
