// <copyright file="UsTaxRuleExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The validation rules the US sales tax requests share.
/// </summary>
public static class UsTaxRuleExtensions
{
    /// <summary>
    /// Requires a state code of two letters (Laravel "size:2" and "alpha").
    /// </summary>
    /// <typeparam name="T">The type of the validated object.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder, for chaining.</returns>
    public static IRuleBuilderOptions<T, string?> StateCode<T>(this IRuleBuilder<T, string?> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule
            .Must(state => state is { Length: 2 } && state.All(char.IsAsciiLetter))
            .WithMessage("The state field must be 2 letters.");
    }

    /// <summary>
    /// Limits the length of a text (Laravel "max").
    /// </summary>
    /// <typeparam name="T">The type of the validated object.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="max">The maximum length.</param>
    /// <param name="label">The label of the field in the message.</param>
    /// <returns>The rule builder, for chaining.</returns>
    public static IRuleBuilderOptions<T, string?> AtMost<T>(this IRuleBuilder<T, string?> rule, int max, string label)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule
            .Must(text => text is null || text.Length <= max)
            .WithMessage($"The {label} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
    }
}
