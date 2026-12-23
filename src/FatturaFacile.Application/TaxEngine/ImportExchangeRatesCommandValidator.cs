// <copyright file="ImportExchangeRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="ImportExchangeRatesCommand"/>.</summary>
public sealed class ImportExchangeRatesCommandValidator : AbstractValidator<ImportExchangeRatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ImportExchangeRatesCommandValidator"/> class.</summary>
    public ImportExchangeRatesCommandValidator()
    {
        _ = RuleFor(c => c.Rates).NotEmpty().Must(r => r!.Count <= 1000).When(c => c.Rates is not null, ApplyConditionTo.CurrentValidator)
            .WithMessage("Between 1 and 1000 rates are required.");
        _ = RuleForEach(c => c.Rates).ChildRules(rate =>
        {
            _ = rate.RuleFor(r => r.RateDate).NotNull();
            _ = rate.RuleFor(r => r.Currency).NotEmpty().Matches("^[A-Za-z]{3}$");
            _ = rate.RuleFor(r => r.RatePerEur).NotNull().InclusiveBetween(0.000001m, 99_999_999m);
        });
    }
}
