// <copyright file="CalculatePackingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Validates <see cref="CalculatePackingQuery"/>: at least one line, each with an item and a quantity greater than zero.
/// </summary>
public sealed class CalculatePackingQueryValidator : AbstractValidator<CalculatePackingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculatePackingQueryValidator"/> class.
    /// </summary>
    public CalculatePackingQueryValidator()
    {
        _ = RuleFor(c => c.Items.Value)
            .Must(lines => lines is { Count: > 0 })
            .WithMessage("The items field is required.")
            .OverridePropertyName("items");
        _ = RuleFor(c => c).Custom(ValidateLines);
    }

    private static void ValidateLines(CalculatePackingQuery query, ValidationContext<CalculatePackingQuery> context)
    {
        if (query.Items.Value is not { Count: > 0 } lines)
        {
            return;
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (lines[index].StockItemId.Value is null)
            {
                context.AddFailure(prefix + "stock_item_id", $"The {InventoryRules.Label(prefix + "stock_item_id")} field is required.");
            }

            if (lines[index].Quantity.Value is not { } quantity)
            {
                context.AddFailure(prefix + "quantity", $"The {InventoryRules.Label(prefix + "quantity")} field is required.");
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(prefix + "quantity", $"The {InventoryRules.Label(prefix + "quantity")} field must be greater than 0.");
            }
        }
    }
}
