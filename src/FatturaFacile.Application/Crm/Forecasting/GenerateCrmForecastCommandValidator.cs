// <copyright file="GenerateCrmForecastCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Validates <see cref="GenerateCrmForecastCommand"/>.</summary>
public sealed class GenerateCrmForecastCommandValidator : AbstractValidator<GenerateCrmForecastCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GenerateCrmForecastCommandValidator"/> class.</summary>
    public GenerateCrmForecastCommandValidator()
    {
        _ = RuleFor(c => c.Period).NotEmpty().MaximumLength(20).OverridePropertyName("period");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(c => c.QuotaAmount).InclusiveBetween(0m, 9_999_999_999_999m).OverridePropertyName("quota_amount");
    }
}
