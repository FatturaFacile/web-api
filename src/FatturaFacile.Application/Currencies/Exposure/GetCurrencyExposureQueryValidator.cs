// <copyright file="GetCurrencyExposureQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Currencies.Rates;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>Validates the day of the exposure.</summary>
public sealed class GetCurrencyExposureQueryValidator : AbstractValidator<GetCurrencyExposureQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCurrencyExposureQueryValidator"/> class.</summary>
    public GetCurrencyExposureQueryValidator()
    {
        _ = RuleFor(q => q.AsOf).IsoDay().OverridePropertyName("as_of");
    }
}
