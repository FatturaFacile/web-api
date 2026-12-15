// <copyright file="ListRatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Validates the filters of the rate list.</summary>
public sealed class ListRatesQueryValidator : AbstractValidator<ListRatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRatesQueryValidator"/> class.</summary>
    public ListRatesQueryValidator()
    {
        _ = RuleFor(q => q.Base).Must(c => c is null || RateQueryRules.IsCurrency(c)).WithMessage("The base must be a three letter currency code.").OverridePropertyName("base");
        _ = RuleFor(q => q.Quote).Must(c => c is null || RateQueryRules.IsCurrency(c)).WithMessage("The quote must be a three letter currency code.").OverridePropertyName("quote");
        _ = RuleFor(q => q.RateType).RateTypeValue().OverridePropertyName("rate_type");
        _ = RuleFor(q => q.From).IsoDay().OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .IsoDay()
            .Must((q, to) => to is null || q.From is null || string.CompareOrdinal(to, q.From) >= 0)
            .WithMessage("The to date must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
