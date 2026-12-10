// <copyright file="SimulateQuoteMarginQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="SimulateQuoteMarginQuery"/> (Laravel "SimulateQuoteRequest").
/// </summary>
public sealed class SimulateQuoteMarginQueryValidator : AbstractValidator<SimulateQuoteMarginQuery>
{
    /// <summary>
    /// The highest percentage.
    /// </summary>
    public const decimal MaxPercent = 100m;

    /// <summary>
    /// The highest target price.
    /// </summary>
    public const decimal MaxPrice = 999_999_999_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SimulateQuoteMarginQueryValidator"/> class.
    /// </summary>
    public SimulateQuoteMarginQueryValidator()
    {
        _ = RuleFor(q => q.Mode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The mode field is required.")
            .Must(QuoteSimulationModes.IsSupported)
            .WithMessage("The selected mode is invalid.")
            .OverridePropertyName("mode");
        _ = RuleFor(q => q.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The value field is required.")
            .Must(value => value >= 0m)
            .WithMessage("The value field must be at least 0.")
            .Must((query, value) => value <= (string.Equals(query.Mode, QuoteSimulationModes.TargetTotalPrice, StringComparison.Ordinal) ? MaxPrice : MaxPercent))
            .WithMessage(query => string.Equals(query.Mode, QuoteSimulationModes.TargetTotalPrice, StringComparison.Ordinal)
                ? "The value field must not be greater than 999999999999."
                : "The value field must not be greater than 100.")
            .OverridePropertyName("value");
        _ = When(q => q.SurchargeAmount is not null, () =>
            RuleFor(q => q.SurchargeAmount)
                .Must(amount => amount >= 0m)
                .WithMessage("The surcharge amount field must be at least 0.")
                .OverridePropertyName("surcharge_amount"));
        _ = When(q => q.SetupCost is not null, () =>
            RuleFor(q => q.SetupCost)
                .Must(cost => cost >= 0m)
                .WithMessage("The setup cost field must be at least 0.")
                .OverridePropertyName("setup_cost"));
        _ = When(q => q.CostExchangeRate is not null, () =>
            RuleFor(q => q.CostExchangeRate)
                .Must(rate => rate > 0m)
                .WithMessage("The cost exchange rate field must be greater than 0.")
                .OverridePropertyName("cost_exchange_rate"));
    }
}
