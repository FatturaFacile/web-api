// <copyright file="RateQueryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Settings;
using FluentValidation;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>The rules shared by the rate requests.</summary>
public static class RateQueryRules
{
    /// <summary>Tells whether a value is a three letter currency code.</summary>
    /// <param name="code">The value.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsCurrency(string? code) => code is { Length: 3 } && code.All(char.IsAsciiLetter);

    /// <summary>Adds the rule of a day written Y-m-d.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The options.</returns>
    public static IRuleBuilderOptions<T, string?> IsoDay<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is null || IsoDate.TryParse(value, out _)).WithMessage("The date must be written Y-m-d.");

    /// <summary>Adds the rule of a known rate type.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The options.</returns>
    public static IRuleBuilderOptions<T, string?> RateTypeValue<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is null || ExchangeRateTypes.All.Contains(value, StringComparer.Ordinal)).WithMessage("The rate type is not valid.");
}
