// <copyright file="ResolveGeoPriceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="ResolveGeoPriceQuery"/>.</summary>
public sealed class ResolveGeoPriceQueryValidator : AbstractValidator<ResolveGeoPriceQuery>
{
    private static readonly string[] Currencies = ["CHF", "EUR"];

    /// <summary>Initializes a new instance of the <see cref="ResolveGeoPriceQueryValidator"/> class.</summary>
    public ResolveGeoPriceQueryValidator()
    {
        _ = RuleFor(q => q.ProductId).NotNull().OverridePropertyName("product_id").WithMessage("The product id field is required.");
        _ = RuleFor(q => q.Quantity).NotNull().OverridePropertyName("quantity").WithMessage("The quantity field is required.");
        _ = RuleFor(q => q.Quantity).InclusiveBetween(0.0001m, 1_000_000_000m).OverridePropertyName("quantity").WithMessage("The quantity field must be greater than 0.");
        _ = RuleFor(q => q.Country).Length(2).OverridePropertyName("country");
        _ = RuleFor(q => q.Canton).Length(2).OverridePropertyName("canton");
        _ = RuleFor(q => q.Region).MaximumLength(60).OverridePropertyName("region");
        _ = RuleFor(q => q.Province).Length(2).OverridePropertyName("province");
        _ = RuleFor(q => q.Currency)
            .Must(static c => c is null || Currencies.Contains(c, StringComparer.Ordinal))
            .OverridePropertyName("currency")
            .WithMessage("The selected currency is invalid.");
        _ = RuleFor(q => q.WeightKg).InclusiveBetween(0m, 1_000_000_000m).OverridePropertyName("weight_kg");
    }
}
