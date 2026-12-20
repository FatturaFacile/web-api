// <copyright file="PreservationRetention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The rules of the retention of a preservation package.</summary>
public static class PreservationRetention
{
    /// <summary>The years a closed package is kept when the settings say nothing about its class.</summary>
    public const int DefaultYears = 10;

    /// <summary>The fewest years a class can be kept.</summary>
    public const int MinYears = 1;

    /// <summary>The most years a class can be kept.</summary>
    public const int MaxYears = 100;

    /// <summary>The source written on a package that takes the default.</summary>
    public const string DefaultSource = "default";

    /// <summary>The source written on a package whose years come from the settings of the company.</summary>
    public const string SettingsSource = "settings";

    /// <summary>Gets the day the retention of a package closed now ends with the default years: the years count from the end of its period, or from today when it has none.</summary>
    /// <param name="periodTo">The last day of the period of the package.</param>
    /// <param name="today">Today.</param>
    /// <returns>The last day of the retention.</returns>
    public static DateOnly Until(DateOnly? periodTo, DateOnly today) => Until(periodTo, today, DefaultYears);

    /// <summary>Gets the day the retention of a package closed now ends: the years count from the end of its period, or from today when it has none.</summary>
    /// <param name="periodTo">The last day of the period of the package.</param>
    /// <param name="today">Today.</param>
    /// <param name="years">The years the package is kept.</param>
    /// <returns>The last day of the retention.</returns>
    public static DateOnly Until(DateOnly? periodTo, DateOnly today, int years) => (periodTo ?? today).AddYears(years);
}
