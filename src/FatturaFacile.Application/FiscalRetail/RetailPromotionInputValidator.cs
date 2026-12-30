// <copyright file="RetailPromotionInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.FiscalRetail;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates a complete <see cref="RetailPromotionInput"/>.</summary>
public sealed class RetailPromotionInputValidator : AbstractValidator<RetailPromotionInput>
{
    /// <summary>Initializes a new instance of the <see cref="RetailPromotionInputValidator"/> class.</summary>
    public RetailPromotionInputValidator()
    {
        _ = RuleFor(p => p.Code).NotEmpty().MaximumLength(40).OverridePropertyName("code");
        _ = RuleFor(p => p.Name).NotEmpty().MaximumLength(190).OverridePropertyName("name");
        _ = RuleFor(p => p.Type).Must(t => t is not null && RetailPromotionTypes.All.Contains(t, StringComparer.Ordinal)).OverridePropertyName("type");
        _ = RuleFor(p => p.Value).GreaterThan(0m).LessThanOrEqualTo(99_999_999m).PrecisionScale(12, 4, ignoreTrailingZeros: true).OverridePropertyName("value");
        _ = RuleFor(p => p.Value).NotNull().When(p => IsKind(p, RetailPromotionTypes.Percentage) || IsKind(p, RetailPromotionTypes.Fixed)).OverridePropertyName("value");
        _ = RuleFor(p => p.Value).LessThanOrEqualTo(100m).When(p => IsKind(p, RetailPromotionTypes.Percentage)).OverridePropertyName("value");
        _ = RuleFor(p => p.ProductId).NotNull().When(IsBuyGet).OverridePropertyName("product_id");
        _ = RuleFor(p => p.BuyQuantity).InclusiveBetween(1, 1000).OverridePropertyName("buy_quantity");
        _ = RuleFor(p => p.BuyQuantity).NotNull().When(IsBuyGet).OverridePropertyName("buy_quantity");
        _ = RuleFor(p => p.GetQuantity).InclusiveBetween(1, 1000).OverridePropertyName("get_quantity");
        _ = RuleFor(p => p.GetQuantity).NotNull().When(IsBuyGet).OverridePropertyName("get_quantity");
        _ = RuleFor(p => p.MinSubtotal).InclusiveBetween(0m, 9_999_999_999m).PrecisionScale(12, 2, ignoreTrailingZeros: true).OverridePropertyName("min_subtotal");
        _ = RuleFor(p => p.EndsAt).Must((p, end) => end is null || p.StartsAt is null || end >= p.StartsAt).OverridePropertyName("ends_at");
        _ = RuleFor(p => p.Weekdays)
            .Must(days => days!.Count <= 7 && days.All(d => d is >= 1 and <= 7) && new HashSet<int>(days).Count == days.Count)
            .When(p => p.Weekdays is not null)
            .OverridePropertyName("weekdays");
        _ = RuleFor(p => p.TimeFrom).Must(IsTime).OverridePropertyName("time_from");
        _ = RuleFor(p => p.TimeFrom).NotNull().When(p => p.TimeTo is not null).OverridePropertyName("time_from");
        _ = RuleFor(p => p.TimeTo).Must(IsTime).OverridePropertyName("time_to");
        _ = RuleFor(p => p.TimeTo).NotNull().When(p => p.TimeFrom is not null).OverridePropertyName("time_to");
        _ = RuleFor(p => p.Priority).InclusiveBetween(-1000, 1000).OverridePropertyName("priority");
    }

    private static bool IsKind(RetailPromotionInput input, string kind) => string.Equals(input.Type, kind, StringComparison.Ordinal);

    private static bool IsBuyGet(RetailPromotionInput input) => IsKind(input, RetailPromotionTypes.BuyXGetY);

    private static bool IsTime(string? value) =>
        value is null || TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
