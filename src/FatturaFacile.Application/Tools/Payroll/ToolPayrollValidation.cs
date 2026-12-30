// <copyright file="ToolPayrollValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TimeTracking;
using FluentValidation;

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>The input rules the payroll tools share. Nothing is silently clamped or replaced: a wrong value is refused.</summary>
public static class ToolPayrollValidation
{
    /// <summary>The largest gross salary accepted.</summary>
    public const decimal MaximumSalary = 100_000_000m;

    /// <summary>The youngest age the tools calculate.</summary>
    public const int MinimumAge = 15;

    /// <summary>The oldest age; pensioners are not covered.</summary>
    public const int MaximumAge = 65;

    /// <summary>Tells whether a year of birth gives a covered age.</summary>
    /// <param name="birthYear">The year of birth.</param>
    /// <param name="year">The calendar year.</param>
    /// <returns>Whether it is accepted.</returns>
    public static bool IsCoveredBirthYear(int? birthYear, int? year) =>
        birthYear is { } birth && year is { } current && birth >= current - MaximumAge && birth <= current - MinimumAge;

    /// <summary>Tells whether a canton is one of the 26.</summary>
    /// <param name="canton">The canton code.</param>
    /// <returns>Whether it is known.</returns>
    public static bool IsCanton(string? canton) =>
        canton is not null && SwissHolidayCalendar.Cantons.Contains(canton, StringComparer.Ordinal);

    /// <summary>Adds the rules of the gross salary and the person.</summary>
    /// <typeparam name="T">The query.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="year">Gets the calendar year.</param>
    /// <param name="amount">Gets the gross amount.</param>
    /// <param name="period">Gets the period of the amount.</param>
    /// <param name="instalments">Gets the number of salaries.</param>
    /// <param name="birthYear">Gets the year of birth.</param>
    public static void AddSalaryRules<T>(
        this AbstractValidator<T> validator,
        Func<T, int?> year,
        Func<T, decimal?> amount,
        Func<T, string?> period,
        Func<T, int?> instalments,
        Func<T, int?> birthYear)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(q => year(q))
            .Must(value => value is { } chosen && ToolPayrollRates.Years.Contains(chosen))
            .WithMessage("There are no rates for this year.")
            .OverridePropertyName("year");
        _ = validator.RuleFor(q => amount(q))
            .Must(value => value is > 0m and <= MaximumSalary)
            .WithMessage("Enter a gross salary above zero.")
            .OverridePropertyName("amount");
        _ = validator.RuleFor(q => period(q))
            .Must(ToolPayrollPeriods.IsKnown)
            .WithMessage("The period is month or year.")
            .OverridePropertyName("period");
        _ = validator.RuleFor(q => instalments(q))
            .Must(value => value is 12 or 13)
            .WithMessage("There are 12 or 13 salaries.")
            .OverridePropertyName("salaries_per_year");
        _ = validator.RuleFor(q => q)
            .Must(q => IsCoveredBirthYear(birthYear(q), year(q)))
            .WithMessage("The age must be between 15 and 65.")
            .OverridePropertyName("birth_year");
    }

    /// <summary>Adds the rule of an optional percentage.</summary>
    /// <typeparam name="T">The query.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">Gets the percentage.</param>
    /// <param name="maximum">The largest value.</param>
    /// <param name="name">The name of the field.</param>
    public static void AddPercentRule<T>(this AbstractValidator<T> validator, Func<T, decimal?> value, decimal maximum, string name)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(q => value(q))
            .Must(percent => percent is null || (percent >= 0m && percent <= maximum))
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The percentage must be between 0 and {maximum}."))
            .OverridePropertyName(name);
    }

    /// <summary>Adds the rule of an optional monthly pension amount.</summary>
    /// <typeparam name="T">The query.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">Gets the amount.</param>
    public static void AddPensionRule<T>(this AbstractValidator<T> validator, Func<T, decimal?> value)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(q => value(q))
            .Must(amount => amount is null or (>= 0m and <= MaximumSalary))
            .WithMessage("The monthly pension amount cannot be negative.")
            .OverridePropertyName("bvg_monthly");
    }
}
