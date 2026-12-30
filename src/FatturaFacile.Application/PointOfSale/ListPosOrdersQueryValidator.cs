// <copyright file="ListPosOrdersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="ListPosOrdersQuery"/>.</summary>
public sealed class ListPosOrdersQueryValidator : AbstractValidator<ListPosOrdersQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPosOrdersQueryValidator"/> class.</summary>
    public ListPosOrdersQueryValidator()
    {
        _ = RuleFor(q => q.Page).InclusiveBetween(1, 1_000_000).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 200).OverridePropertyName("per_page");
    }
}
