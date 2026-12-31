// <copyright file="ListSdsDeliveriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates the dispatch ledger filters and page.</summary>
public sealed class ListSdsDeliveriesQueryValidator : SdsLedgerFilterValidator<ListSdsDeliveriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSdsDeliveriesQueryValidator"/> class.</summary>
    public ListSdsDeliveriesQueryValidator()
        : base(q => q.Filter)
    {
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page").WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page").WithMessage("The per page field must be between 1 and 100.");
    }
}
