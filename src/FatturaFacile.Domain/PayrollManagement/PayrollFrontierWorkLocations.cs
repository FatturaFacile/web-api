// <copyright file="PayrollFrontierWorkLocations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>Where a cross-border employee worked on a day. The codes are what the API reports and the UI translates.</summary>
public static class PayrollFrontierWorkLocations
{
    /// <summary>A day in the Swiss office.</summary>
    public const string SwissOffice = "swiss_office";

    /// <summary>A day teleworked from Italy.</summary>
    public const string ItalyRemote = "italy_remote";

    /// <summary>A business trip in Switzerland.</summary>
    public const string BusinessTravelCh = "business_travel_ch";

    /// <summary>A business trip elsewhere.</summary>
    public const string BusinessTravelOther = "business_travel_other";

    /// <summary>A day of leave or holiday.</summary>
    public const string LeaveHoliday = "leave_holiday";

    /// <summary>Gets every location.</summary>
    public static IReadOnlyList<string> All { get; } = [SwissOffice, ItalyRemote, BusinessTravelCh, BusinessTravelOther, LeaveHoliday];

    /// <summary>Tells whether a day was worked on Swiss soil: the basis of the cantonal financial compensation.</summary>
    /// <param name="location">The location.</param>
    /// <returns><see langword="true"/> for a day in Switzerland.</returns>
    public static bool IsSwissWork(string location) =>
        string.Equals(location, SwissOffice, StringComparison.Ordinal) || string.Equals(location, BusinessTravelCh, StringComparison.Ordinal);

    /// <summary>Tells whether a day counts as effective working time (the denominator of the teleworking ratio).</summary>
    /// <param name="location">The location.</param>
    /// <returns><see langword="true"/> unless the day is leave.</returns>
    public static bool IsEffectiveWork(string location) => !string.Equals(location, LeaveHoliday, StringComparison.Ordinal);
}
