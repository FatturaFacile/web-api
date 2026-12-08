// <copyright file="ItalianVatPlafondModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The reference modes of the plafond of the habitual exporter.
/// </summary>
public static class ItalianVatPlafondModes
{
    /// <summary>The plafond of a year is the export turnover of the previous year.</summary>
    public const string CalendarYear = "calendar_year";

    /// <summary>The plafond is the export turnover of the twelve whole months before the month of the date.</summary>
    public const string MobileTwelveMonths = "mobile_12_months";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [CalendarYear, MobileTwelveMonths];
}
