// <copyright file="F24RavvedimentoCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// The ravvedimento operoso of a late payment (Laravel "F24RavvedimentoCalculator"): the reduced penalty by days of delay and the daily
/// legal interest, as extra lines next to the tax.
/// </summary>
public static partial class F24RavvedimentoCalculator
{
    private const decimal SprintDailyPercent = 0.1m;

    private const int SprintDays = 14;

    private static readonly (int Days, decimal Percent)[] Tiers = [(30, 1.5m), (90, 1.67m), (365, 3.75m), (730, 4.29m)];

    [GeneratedRegex(@"^60\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VatCode { get; }

    [GeneratedRegex(@"^200\d$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IresCode { get; }

    /// <summary>Gets the reduced penalty, as percent of the tax.</summary>
    /// <param name="daysLate">The days of delay.</param>
    /// <returns>The percent.</returns>
    public static decimal PenaltyPercent(int daysLate) =>
        daysLate <= SprintDays
            ? SprintDailyPercent * daysLate
            : Tiers.Where(t => daysLate <= t.Days).Select(t => t.Percent).DefaultIfEmpty(Tiers[^1].Percent).First();

    /// <summary>Computes the penalty and interest lines, empty when the payment is not late.</summary>
    /// <param name="tax">The late line.</param>
    /// <param name="dueDate">The day it was due.</param>
    /// <param name="paymentDate">The day it is paid.</param>
    /// <param name="legalInterestPercent">The yearly legal interest.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<F24DraftLineDto> Lines(F24DraftLineDto tax, DateOnly dueDate, DateOnly paymentDate, decimal legalInterestPercent)
    {
        ArgumentNullException.ThrowIfNull(tax);
        var days = paymentDate.DayNumber - dueDate.DayNumber;
        if (days <= 0 || tax.DebitAmount <= 0m)
        {
            return [];
        }

        var (interestCode, penaltyCode) = Codes(tax.Section, tax.TaxCode);
        var penalty = Truncate(tax.DebitAmount * PenaltyPercent(days) / 100m, 2);
        var interest = Interest(tax.DebitAmount, days, dueDate, legalInterestPercent);
        (string Code, decimal Amount, string Kind)[] extras = [(penaltyCode, penalty, F24LineKinds.RavvedimentoPenalty), (interestCode, interest, F24LineKinds.RavvedimentoInterest)];
        return
        [
            .. extras.Where(e => e.Amount > 0m).Select(e => tax with
            {
                Section = F24Sections.Erario,
                TaxCode = e.Code,
                DebitAmount = e.Amount,
                CreditAmount = 0m,
                LineKind = e.Kind,
                Description = e.Kind,
            }),
        ];
    }

    private static decimal Interest(decimal tax, int days, DateOnly dueDate, decimal percent)
    {
        var total = 0m;
        var cursor = dueDate;
        var remaining = days;
        while (remaining > 0)
        {
            var inYear = Math.Min(remaining, new DateOnly(cursor.Year + 1, 1, 1).DayNumber - cursor.DayNumber);
            var yearDays = DateTime.IsLeapYear(cursor.Year) ? 366 : 365;
            total += Truncate(tax * percent * inYear / (yearDays * 100), 8);
            cursor = cursor.AddDays(inYear);
            remaining -= inYear;
        }

        return Truncate(total + 0.005m, 2);
    }

    private static decimal Truncate(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.ToZero);

    private static (string Interest, string Penalty) Codes(string section, string taxCode)
    {
        var erario = string.Equals(section, F24Sections.Erario, StringComparison.Ordinal);
        if (erario && VatCode.IsMatch(taxCode))
        {
            return ("1991", "8904");
        }

        return erario && IresCode.IsMatch(taxCode) ? ("1989", "8918") : ("1989", "8901");
    }
}
