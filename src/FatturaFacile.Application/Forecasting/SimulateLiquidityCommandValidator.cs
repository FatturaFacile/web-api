// <copyright file="SimulateLiquidityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Checks a simulation request.</summary>
public sealed class SimulateLiquidityCommandValidator : AbstractValidator<SimulateLiquidityCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateLiquidityCommandValidator"/> class.</summary>
    public SimulateLiquidityCommandValidator()
    {
        _ = RuleFor(c => c.HorizonDays)
            .NotNull()
            .Must(v => v is null or ForecastingRules.ShortHorizonDays or ForecastingRules.LongHorizonDays)
            .WithMessage("The selected horizon days is invalid.")
            .OverridePropertyName("horizon_days");
        _ = When(c => c.WhatIf is not null, () =>
        {
            _ = RuleFor(c => c.WhatIf!.GlobalCustomerDelayShiftDays).InclusiveBetween(-60, 90).OverridePropertyName("what_if.global_customer_delay_shift_days");
            _ = RuleFor(c => c.WhatIf!.RevenueGrowthPercentage).InclusiveBetween(-100m, 300m).OverridePropertyName("what_if.revenue_growth_percentage");
            _ = RuleFor(c => c.WhatIf!.SupplierPaymentExtensionDays).InclusiveBetween(0, 90).OverridePropertyName("what_if.supplier_payment_extension_days");
            _ = RuleFor(c => c.WhatIf!.InterestRateDelta).InclusiveBetween(0m, 25m).OverridePropertyName("what_if.interest_rate_delta");
        });
    }
}
