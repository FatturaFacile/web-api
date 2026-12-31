// <copyright file="ListAdrUnCatalogQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates the filters of the UN catalogue.</summary>
public sealed class ListAdrUnCatalogQueryValidator : AbstractValidator<ListAdrUnCatalogQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAdrUnCatalogQueryValidator"/> class.</summary>
    public ListAdrUnCatalogQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("q").WithMessage("The q field must not be greater than 100 characters.");
        _ = RuleFor(q => q.HazardClass).Must(c => c is null || AdrValues.HazardClasses.Contains(c, StringComparer.Ordinal))
            .OverridePropertyName("hazard_class").WithMessage("The selected hazard class is invalid.");
        _ = RuleFor(q => q.PackingGroup).Must(g => g is null || AdrValues.PackingGroups.Contains(g, StringComparer.Ordinal))
            .OverridePropertyName("packing_group").WithMessage("The selected packing group is invalid.");
        _ = RuleFor(q => q.TunnelCode).MaximumLength(12).OverridePropertyName("tunnel_code").WithMessage("The tunnel code field must not be greater than 12 characters.");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page").WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page").WithMessage("The per page field must be between 1 and 100.");
    }
}
