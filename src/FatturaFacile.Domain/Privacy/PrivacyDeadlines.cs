// <copyright file="PrivacyDeadlines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The limits of the period in which a data subject request must be answered.
/// </summary>
public static class PrivacyDeadlines
{
    /// <summary>
    /// The default answer period, in days (to be confirmed by the data protection officer).
    /// </summary>
    public const int DefaultDeadlineDays = 30;

    /// <summary>
    /// The shortest answer period a company can configure.
    /// </summary>
    public const int MinDeadlineDays = 1;

    /// <summary>
    /// The longest answer period a company can configure.
    /// </summary>
    public const int MaxDeadlineDays = 90;

    /// <summary>
    /// The longest extension of a request, in days.
    /// </summary>
    public const int MaxExtensionDays = 60;

    /// <summary>
    /// Determines whether a number of days is a valid answer period.
    /// </summary>
    /// <param name="days">The days.</param>
    /// <returns><see langword="true"/> when it is within the limits.</returns>
    public static bool IsValidDeadline(int days) => days is >= MinDeadlineDays and <= MaxDeadlineDays;
}
