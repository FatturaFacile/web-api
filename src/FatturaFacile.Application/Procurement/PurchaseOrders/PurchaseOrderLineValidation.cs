// <copyright file="PurchaseOrderLineValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The rules of the lines of a purchase order request (Laravel "StorePurchaseOrderRequest::lineRules"), shared by the
/// create and the update of a draft.
/// </summary>
public static class PurchaseOrderLineValidation
{
    /// <summary>
    /// The maximum length of a line description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <summary>
    /// The maximum length of a unit of measure.
    /// </summary>
    public const int UomMaxLength = 20;

    /// <summary>
    /// Adds a failure for every rule the lines break.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="lines">The lines of the request.</param>
    /// <param name="context">The validation context that receives the failures.</param>
    public static void Validate<T>(IReadOnlyList<PurchaseOrderLineInput> lines, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(context);
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            Quantity(line, key, context);
            Price(line, key, context);
            Text(line.Description, key + "description", DescriptionMaxLength, context);
            Text(line.Uom, key + "uom", UomMaxLength, context);
            Text(line.BaseUom, key + "base_uom", UomMaxLength, context);
            Cascade(line, key, context);
            Factor(line, key, context);
            if (line.TaxRate is { } rate)
            {
                Range(rate, key + "tax_rate", 2, context);
            }
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');

    private static void Quantity<T>(PurchaseOrderLineInput line, string key, ValidationContext<T> context)
    {
        var field = key + "quantity_ordered";
        if (line.QuantityOrdered is not { } quantity)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
        else if (quantity <= 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be greater than 0.");
        }
        else if (!ProcurementInputs.HasAtMostDecimals(quantity, 4))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-4 decimal places.");
        }
    }

    private static void Price<T>(PurchaseOrderLineInput line, string key, ValidationContext<T> context)
    {
        if (line.UnitPrice is { } price)
        {
            NonNegative(price, key + "unit_price", context);
        }

        if (line.UnitWeight is { } weight)
        {
            NonNegative(weight, key + "unit_weight", context);
        }
    }

    private static void NonNegative<T>(decimal value, string field, ValidationContext<T> context)
    {
        if (value < 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 0.");
        }
        else if (!ProcurementInputs.HasAtMostDecimals(value, 4))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-4 decimal places.");
        }
    }

    private static void Text<T>(string? value, string field, int maxLength, ValidationContext<T> context)
    {
        if (value is not null && value.Length > maxLength)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void Cascade<T>(PurchaseOrderLineInput line, string key, ValidationContext<T> context)
    {
        if (line.DiscountCascade is not { } steps)
        {
            return;
        }

        var field = key + "discount_cascade";
        if (steps.Count > PurchasePricing.MaxCascadeSteps)
        {
            context.AddFailure(field, $"The {Label(field)} field must not have more than {PurchasePricing.MaxCascadeSteps.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var step = 0; step < steps.Count; step++)
        {
            var stepField = field + "." + step.ToString(CultureInfo.InvariantCulture);
            if (steps[step] < 0m)
            {
                context.AddFailure(stepField, $"The {Label(stepField)} field must be at least 0.");
            }
            else if (steps[step] > ProcurementLimits.MaxPercent)
            {
                context.AddFailure(stepField, $"The {Label(stepField)} field must not be greater than 100.");
            }
        }
    }

    private static void Factor<T>(PurchaseOrderLineInput line, string key, ValidationContext<T> context)
    {
        if (line.UomConversionFactor is not { } factor)
        {
            return;
        }

        var field = key + "uom_conversion_factor";
        if (factor <= 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be greater than 0.");
        }
        else if (!ProcurementInputs.HasAtMostDecimals(factor, 6))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-6 decimal places.");
        }
    }

    private static void Range<T>(decimal value, string field, int decimals, ValidationContext<T> context)
    {
        if (value < 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 0.");
        }
        else if (value > ProcurementLimits.MaxPercent)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than 100.");
        }
        else if (!ProcurementInputs.HasAtMostDecimals(value, decimals))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-{decimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }
}
