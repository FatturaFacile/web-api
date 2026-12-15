// <copyright file="ResolveRateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Validates the resolution of a rate.</summary>
public sealed class ResolveRateQueryValidator : AbstractValidator<ResolveRateQuery>
{
    private const int MaxReference = 80;

    /// <summary>Initializes a new instance of the <see cref="ResolveRateQueryValidator"/> class.</summary>
    public ResolveRateQueryValidator()
    {
        _ = RuleFor(q => q.Base).Must(RateQueryRules.IsCurrency).WithMessage("The base must be a three letter currency code.").OverridePropertyName("base");
        _ = RuleFor(q => q.Quote).Must(RateQueryRules.IsCurrency).WithMessage("The quote must be a three letter currency code.").OverridePropertyName("quote");
        _ = RuleFor(q => q.Date).NotEmpty().IsoDay().OverridePropertyName("date");
        _ = RuleFor(q => q.RateType).RateTypeValue().OverridePropertyName("rate_type");
        _ = RuleFor(q => q.ContractReference).MaximumLength(MaxReference).OverridePropertyName("contract_reference");
    }
}
