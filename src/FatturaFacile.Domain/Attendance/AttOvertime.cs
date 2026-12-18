// <copyright file="AttOvertime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// Splits the minutes of a day into the overtime categories from the running total of the week: the overtime of a day is the overtime of
/// the week up to that day minus the overtime of the week up to the day before, so the days add up to the weekly figure.
/// </summary>
public static class AttOvertime
{
    /// <summary>
    /// Switzerland: above the weekly contract and up to the legal cap is contractual overtime (Ueberstunden, art. 321c CO), above the
    /// legal cap statutory overtime (Ueberzeit, art. 12 and 13 ArG).
    /// </summary>
    /// <param name="weekMinutesBefore">The minutes of the week before the day.</param>
    /// <param name="dayMinutes">The minutes of the day.</param>
    /// <param name="contractualMinutes">The contractual week.</param>
    /// <param name="legalCapMinutes">The legal weekly maximum.</param>
    /// <returns>The contractual and the statutory overtime of the day.</returns>
    public static (int Ueberstunden, int Ueberzeit) Swiss(int weekMinutesBefore, int dayMinutes, int contractualMinutes, int legalCapMinutes)
    {
        var contractual = Math.Min(contractualMinutes, legalCapMinutes);
        var (beforeContractual, beforeStatutory) = Up(weekMinutesBefore, contractual, legalCapMinutes);
        var (afterContractual, afterStatutory) = Up(weekMinutesBefore + dayMinutes, contractual, legalCapMinutes);
        return (afterContractual - beforeContractual, afterStatutory - beforeStatutory);
    }

    /// <summary>Italy: the minutes above the contractual week are overtime (art. 5 D.Lgs. 66/2003).</summary>
    /// <param name="weekMinutesBefore">The minutes of the week before the day.</param>
    /// <param name="dayMinutes">The minutes of the day.</param>
    /// <param name="contractualMinutes">The contractual week.</param>
    /// <returns>The overtime of the day.</returns>
    public static int Italian(int weekMinutesBefore, int dayMinutes, int contractualMinutes) =>
        Math.Max(0, weekMinutesBefore + dayMinutes - contractualMinutes) - Math.Max(0, weekMinutesBefore - contractualMinutes);

    private static (int Contractual, int Statutory) Up(int total, int contractual, int cap) =>
        (Math.Max(0, Math.Min(total, cap) - contractual), Math.Max(0, total - cap));
}
