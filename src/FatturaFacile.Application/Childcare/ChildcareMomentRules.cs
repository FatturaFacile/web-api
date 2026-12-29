// <copyright file="ChildcareMomentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>The rules shared by the attendance requests.</summary>
public static class ChildcareMomentRules
{
    /// <summary>Requires an empty value or a date and time.</summary>
    /// <typeparam name="T">The request.</typeparam>
    /// <param name="rule">The rule.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> Moment<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is null || ChildcareClock.TryParseMoment(value, out _)).WithMessage("The value must be a valid date.");

    /// <summary>Requires an empty value or a temperature between 34 and 43 with one decimal at most.</summary>
    /// <param name="temperature">The temperature.</param>
    /// <returns>Whether it is valid.</returns>
    public static bool IsTemperature(decimal? temperature) =>
        temperature is not { } value || (value >= 34m && value <= 43m && decimal.Round(value, 1, MidpointRounding.ToZero) == value);
}
