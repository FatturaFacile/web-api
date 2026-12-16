// <copyright file="RevaluationPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>The periods a revaluation can close.</summary>
public static class RevaluationPeriods
{
    /// <summary>Tells whether a day closes a period of the given type.</summary>
    /// <param name="periodEnd">The day.</param>
    /// <param name="periodType">The period type.</param>
    /// <returns><see langword="true"/> for the last day of a month, of a quarter for a quarterly period.</returns>
    public static bool IsValidEnd(DateOnly periodEnd, string periodType)
    {
        var monthEnd = periodEnd.Day == DateTime.DaysInMonth(periodEnd.Year, periodEnd.Month);
        return string.Equals(periodType, CurrencyRevaluationPeriodTypes.Quarterly, StringComparison.Ordinal)
            ? monthEnd && periodEnd.Month % 3 == 0
            : monthEnd;
    }
}
