// <copyright file="ListGeoPriceListsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="ListGeoPriceListsQuery"/>.</summary>
public sealed class ListGeoPriceListsQueryValidator : AbstractValidator<ListGeoPriceListsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListGeoPriceListsQueryValidator"/> class.</summary>
    public ListGeoPriceListsQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
        _ = RuleFor(q => q.CurrencyCode).Length(3).OverridePropertyName("currency_code");
    }
}
