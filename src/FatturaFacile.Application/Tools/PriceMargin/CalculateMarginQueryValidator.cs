// <copyright file="CalculateMarginQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>Validates a margin calculation.</summary>
public sealed class CalculateMarginQueryValidator : AbstractValidator<CalculateMarginQuery>
{
    /// <summary>The largest margin accepted in margin mode: 100 % would need an infinite price.</summary>
    public const decimal MaximumMarginPercent = 99.99m;

    private const decimal MaximumPercent = 1_000_000m;

    private static readonly string[] Modes = [MarginModes.Price, MarginModes.Markup, MarginModes.Margin];

    /// <summary>Initializes a new instance of the <see cref="CalculateMarginQueryValidator"/> class.</summary>
    public CalculateMarginQueryValidator()
    {
        _ = RuleFor(q => q.Input.Country)
            .Must(c => c is not null && ToolCountries.All.Contains(c, StringComparer.Ordinal))
            .WithMessage("The country is not supported.")
            .OverridePropertyName("country");
        _ = RuleFor(q => q.Input.VatRate).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("vat_rate");
        _ = RuleFor(q => q.Input.Cost).NotNull().InclusiveBetween(0m, ToolAmounts.MaximumAmount).OverridePropertyName("cost");
        _ = RuleFor(q => q.Input.Mode)
            .Must(m => Modes.Contains(m, StringComparer.Ordinal))
            .WithMessage("The mode must be price, markup or margin.")
            .OverridePropertyName("mode");
        _ = RuleFor(q => q.Input.Value).NotNull().OverridePropertyName("value");
        _ = RuleFor(q => q.Input.Value)
            .InclusiveBetween(0m, ToolAmounts.MaximumAmount)
            .When(q => string.Equals(q.Input.Mode, MarginModes.Price, StringComparison.Ordinal))
            .OverridePropertyName("value");
        _ = RuleFor(q => q.Input.Value)
            .InclusiveBetween(-100m, MaximumPercent)
            .When(q => string.Equals(q.Input.Mode, MarginModes.Markup, StringComparison.Ordinal))
            .OverridePropertyName("value");
        _ = RuleFor(q => q.Input.Value)
            .InclusiveBetween(-MaximumPercent, MaximumMarginPercent)
            .When(q => string.Equals(q.Input.Mode, MarginModes.Margin, StringComparison.Ordinal))
            .OverridePropertyName("value");
        _ = RuleFor(q => q.Input.DiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("discount_percent");
    }
}
