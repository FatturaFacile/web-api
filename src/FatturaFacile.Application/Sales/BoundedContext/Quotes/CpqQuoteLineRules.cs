// <copyright file="CpqQuoteLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// The rules of the "lines" of a CPQ quote: at least one line, each with a description, a quantity of at least 0.001, a price
/// and discount and tax rates between 0 and 100.
/// </summary>
public static class CpqQuoteLineRules
{
    private const string Field = "lines";
    private const decimal MinimumQuantity = 0.001m;
    private const decimal MaximumPercent = 100m;
    private const int DescriptionMax = 200;

    /// <summary>
    /// Adds the line rules to a validator.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="selector">The lines of the command.</param>
    public static void Apply<T>(this AbstractValidator<T> validator, Expression<Func<T, IReadOnlyList<CpqQuoteLineInput>?>> selector)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(selector).Custom((lines, context) =>
        {
            if (lines is null)
            {
                context.AddFailure(Field, SbcRules.Required(Field));
                return;
            }

            if (lines.Count == 0)
            {
                context.AddFailure(Field, "The lines field must have at least 1 items.");
            }

            for (var index = 0; index < lines.Count; index++)
            {
                CheckLine(lines[index], index, context);
            }
        });
    }

    private static void CheckLine<T>(CpqQuoteLineInput line, int index, ValidationContext<T> context)
    {
        var prefix = Field + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
        var description = line.Description.Value;
        if (string.IsNullOrWhiteSpace(description))
        {
            context.AddFailure(prefix + "description", SbcRules.Required(prefix + "description"));
        }
        else if (description.Length > DescriptionMax)
        {
            context.AddFailure(prefix + "description", SbcRules.TooLong(prefix + "description", DescriptionMax));
        }

        CheckNumber(line.Quantity.Value, prefix + "quantity", min: MinimumQuantity, max: null, required: true, context);
        CheckNumber(line.UnitPrice.Value, prefix + "unit_price", min: 0m, max: null, required: true, context);
        CheckNumber(line.DiscountPct.Value, prefix + "discount_pct", min: 0m, max: MaximumPercent, required: false, context);
        CheckNumber(line.TaxRate.Value, prefix + "tax_rate", min: 0m, max: MaximumPercent, required: false, context);
    }

    private static void CheckNumber<T>(decimal? value, string key, decimal min, decimal? max, bool required, ValidationContext<T> context)
    {
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(key, SbcRules.Required(key));
            }
        }
        else if (number < min)
        {
            context.AddFailure(key, SbcRules.AtLeast(key, min.ToString(CultureInfo.InvariantCulture)));
        }
        else if (max is { } limit && number > limit)
        {
            context.AddFailure(key, SbcRules.AtMost(key, limit.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
