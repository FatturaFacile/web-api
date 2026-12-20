// <copyright file="ItalianPayrollRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The rules the commands of the Italian payroll share, with the messages of the Laravel form requests.</summary>
public static class ItalianPayrollRules
{
    /// <summary>Writes the name of a field the way the messages do.</summary>
    /// <param name="name">The field, like "mappings.0.causal_code".</param>
    /// <returns>The label.</returns>
    public static string Label(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.Replace('_', ' ');
    }

    /// <summary>Checks a text that must be present and one of a list.</summary>
    /// <typeparam name="T">The type of the command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="value">The value.</param>
    /// <param name="name">The field.</param>
    /// <param name="allowed">The accepted values.</param>
    public static void RequiredIn<T>(ValidationContext<T> context, string? value, string name, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(allowed);
        if (string.IsNullOrEmpty(value))
        {
            context.AddFailure(name, $"The {Label(name)} field is required.");
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(name, $"The selected {Label(name)} is invalid.");
        }
    }

    /// <summary>Checks an amount: a number of at least zero with at most two decimals.</summary>
    /// <typeparam name="T">The type of the command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="value">The amount.</param>
    /// <param name="name">The field.</param>
    /// <param name="required">True when the amount must be present.</param>
    public static void Amount<T>(ValidationContext<T> context, decimal? value, string name, bool required)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value is not { } amount)
        {
            if (required)
            {
                context.AddFailure(name, $"The {Label(name)} field is required.");
            }

            return;
        }

        if (amount < 0m)
        {
            context.AddFailure(name, $"The {Label(name)} field must be at least 0.");
        }

        if (!ItalianPayrollAmounts.IsCents(amount))
        {
            context.AddFailure(name, $"The {Label(name)} field must have 0-2 decimal places.");
        }
    }

    /// <summary>Checks that a list is present and not empty.</summary>
    /// <typeparam name="T">The type of the command.</typeparam>
    /// <typeparam name="TItem">The type of the items.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="items">The list.</param>
    /// <param name="name">The field.</param>
    /// <returns>True when the list has items to check.</returns>
    public static bool RequiredList<T, TItem>(ValidationContext<T> context, IReadOnlyList<TItem>? items, string name)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (items is null)
        {
            context.AddFailure(name, $"The {Label(name)} field is required.");
            return false;
        }

        if (items.Count == 0)
        {
            context.AddFailure(name, $"The {Label(name)} field must have at least 1 items.");
            return false;
        }

        return true;
    }

    /// <summary>Writes the key of an item of a list.</summary>
    /// <param name="list">The list.</param>
    /// <param name="index">The position.</param>
    /// <param name="field">The field of the item.</param>
    /// <returns>The key, like "mappings.0.causal_code".</returns>
    public static string ItemKey(string list, int index, string field) =>
        string.Create(CultureInfo.InvariantCulture, $"{list}.{index}.{field}");
}
