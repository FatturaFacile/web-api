// <copyright file="FiscalCalendarTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The shapes of a fiscal calendar (column "calendar_type" of "fiscal_calendars").
/// </summary>
public static class FiscalCalendarTypes
{
    /// <summary>
    /// Twelve periods of one month each.
    /// </summary>
    public const string CalendarYear = "calendar_year";

    /// <summary>
    /// Quarters of 4, 4 and 5 weeks; a 53rd week goes to the last period.
    /// </summary>
    public const string FourFourFive = "four_four_five";

    /// <summary>
    /// Twelve periods ending on the same weekday near each month end, so that a year has 52 or 53 weeks.
    /// </summary>
    public const string FiftyTwoFiftyThree = "fifty_two_fifty_three";

    /// <summary>
    /// Gets the known shapes.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [CalendarYear, FourFourFive, FiftyTwoFiftyThree];
}
