// <copyright file="ConsolidationLedgerWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The dates a member is read for: the fiscal year of the member can be shifted against the group by up to 11 months, and a member on
/// the interim basis is read for the twelve months that end with its period.
/// </summary>
public static class ConsolidationLedgerWindow
{
    /// <summary>
    /// The number of months of the interim basis.
    /// </summary>
    public const int InterimMonths = 12;

    /// <summary>
    /// Finds the first and last day a member is read for.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <param name="yearStart">The first day of the fiscal year of the group.</param>
    /// <param name="periodEnd">The last day of the period of the group.</param>
    /// <returns>The first and last day.</returns>
    public static (DateOnly Start, DateOnly End) For(ConsolidationMember member, DateOnly yearStart, DateOnly periodEnd)
    {
        ArgumentNullException.ThrowIfNull(member);
        var end = Shift(periodEnd, member.FiscalYearOffsetMonths);
        var start = string.Equals(member.ConsolidationBasis, ConsolidationVocabulary.BasisInterimTwelveMonths, StringComparison.Ordinal)
            ? end.AddMonths(-InterimMonths).AddDays(1)
            : Shift(yearStart, member.FiscalYearOffsetMonths);
        return (start, end);
    }

    private static DateOnly Shift(DateOnly date, int months)
    {
        var shifted = date.AddMonths(months);
        var lastOfMonth = date.AddDays(1).Month != date.Month;
        return lastOfMonth ? new DateOnly(shifted.Year, shifted.Month, DateTime.DaysInMonth(shifted.Year, shifted.Month)) : shifted;
    }
}
