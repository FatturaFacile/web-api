// <copyright file="WhatIfValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="WhatIf"/>.</summary>
public sealed class WhatIfValidator : AbstractValidator<WhatIf>
{
    private const decimal Limit = 1_000_000_000_000m;

    /// <summary>Initializes a new instance of the <see cref="WhatIfValidator"/> class.</summary>
    public WhatIfValidator()
    {
        Percent(RuleFor(w => w.EbitdaChangePercent), "ebitda_change_percent");
        Percent(RuleFor(w => w.RevenueChangePercent), "revenue_change_percent");
        Percent(RuleFor(w => w.DebtServiceChangePercent), "debt_service_change_percent");
        Amount(RuleFor(w => w.ExtraLiquidity), "extra_liquidity", -Limit);
        Amount(RuleFor(w => w.ExpectedCashFlowSixMonths), "expected_cash_flow_6m", -Limit);
        Amount(RuleFor(w => w.DebtServiceSixMonths), "debt_service_6m", 0m);
        Amount(RuleFor(w => w.OpeningLiquidity), "opening_liquidity", -Limit);
    }

    private static void Percent(IRuleBuilderInitial<WhatIf, decimal?> rule, string name) => Range(rule, name, -100m, 1000m);

    private static void Amount(IRuleBuilderInitial<WhatIf, decimal?> rule, string name, decimal minimum) => Range(rule, name, minimum, Limit);

    private static void Range(IRuleBuilderInitial<WhatIf, decimal?> rule, string name, decimal minimum, decimal maximum) =>
        _ = rule
            .Must(v => v is null || (v >= minimum && v <= maximum))
            .OverridePropertyName("what_if." + name)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The what if.{name.Replace('_', ' ')} field must be between {minimum} and {maximum}."));
}
