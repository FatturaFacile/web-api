// <copyright file="HealthExpenseChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Shared checks of the health expense validators. Messages never repeat the submitted value.</summary>
internal static class HealthExpenseChecks
{
    /// <summary>Fails when the field is missing.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="missing">Whether the value is missing.</param>
    public static void Required<T>(ValidationContext<T> context, string field, bool missing)
    {
        if (missing)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
    }

    /// <summary>Fails when the value is not one of the allowed values.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The submitted value.</param>
    /// <param name="allowed">The allowed values.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (value is not null && !allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Fails when the value does not match the pattern.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The submitted value.</param>
    /// <param name="pattern">The pattern.</param>
    public static void Matches<T>(ValidationContext<T> context, string field, string? value, string pattern)
    {
        if (value is not null && !Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Fails when the value is too long.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The submitted value.</param>
    /// <param name="maximum">The maximum length.</param>
    public static void MaxLength<T>(ValidationContext<T> context, string field, string? value, int maximum)
    {
        if (value?.Length > maximum)
        {
            context.AddFailure(field, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {maximum} characters."));
        }
    }

    /// <summary>Fails when the year is outside the accepted range.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="year">The submitted year.</param>
    public static void YearRange<T>(ValidationContext<T> context, int? year)
    {
        if (year is < HealthExpenseFormat.FirstYear or > HealthExpenseFormat.LastYear)
        {
            context.AddFailure("year", string.Create(System.Globalization.CultureInfo.InvariantCulture, $"The year field must be between {HealthExpenseFormat.FirstYear} and {HealthExpenseFormat.LastYear}."));
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
