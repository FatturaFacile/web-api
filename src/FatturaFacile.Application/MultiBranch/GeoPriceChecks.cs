// <copyright file="GeoPriceChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Field rules shared by the validators of the geographic price lists.</summary>
public static class GeoPriceChecks
{
    /// <summary>The largest number of item prices of a list.</summary>
    public const int MaxOverrides = 5000;

    /// <summary>Checks the item prices of a request.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="rows">The item prices.</param>
    public static void Overrides<T>(ValidationContext<T> context, IReadOnlyList<GeoPriceOverrideInput> rows)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Count > MaxOverrides)
        {
            context.AddFailure("overrides", $"The overrides field must not have more than {MaxOverrides.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var row = rows[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"overrides.{index}.");
            if (row.ProductId is null)
            {
                context.AddFailure(prefix + "product_id", "The product id field is required.");
            }

            if (row.OverrideUnitPrice is null)
            {
                context.AddFailure(prefix + "override_unit_price", "The override unit price field is required.");
            }
            else if (row.OverrideUnitPrice < 0m)
            {
                context.AddFailure(prefix + "override_unit_price", "The override unit price field must be at least 0.");
            }

            if (row.MinQuantity <= 0m)
            {
                context.AddFailure(prefix + "min_quantity", "The min quantity field must be greater than 0.");
            }
        }
    }
}
