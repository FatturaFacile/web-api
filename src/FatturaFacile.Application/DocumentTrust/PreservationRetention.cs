// <copyright file="PreservationRetention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The retention a package takes when it is closed, until the settings of the module decide it per class of document.</summary>
public static class PreservationRetention
{
    /// <summary>The years a closed package is kept.</summary>
    public const int DefaultYears = 10;

    /// <summary>The source written on a package that takes the default.</summary>
    public const string DefaultSource = "default";

    /// <summary>Gets the day the retention of a package closed now ends: the years count from the end of its period, or from today when it has none.</summary>
    /// <param name="periodTo">The last day of the period of the package.</param>
    /// <param name="today">Today.</param>
    /// <returns>The last day of the retention.</returns>
    public static DateOnly Until(DateOnly? periodTo, DateOnly today) => (periodTo ?? today).AddYears(DefaultYears);
}
