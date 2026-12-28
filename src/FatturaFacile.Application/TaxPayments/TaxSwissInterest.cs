// <copyright file="TaxSwissInterest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Interest on Swiss tax installments (Laravel "SwissTaxInterestCalculator"): remunerative interest on amounts paid before the due date and
/// default interest on amounts paid late or still open after the grace period.
/// </summary>
public static class TaxSwissInterest
{
    /// <summary>The kind of the interest on early payments.</summary>
    public const string Remunerative = "remunerative";

    /// <summary>The kind of the interest on late payments.</summary>
    public const string Late = "default";

    /// <summary>Computes the interest.</summary>
    /// <param name="installments">The installments.</param>
    /// <param name="asOf">The day open amounts are charged up to.</param>
    /// <param name="rule">The rates, day basis and grace days.</param>
    /// <returns>The interest.</returns>
    public static TaxSwissInterestResult Calculate(IReadOnlyList<TaxSwissInstallment> installments, DateOnly asOf, TaxSwissAuthorityRule rule)
    {
        ArgumentNullException.ThrowIfNull(installments);
        ArgumentNullException.ThrowIfNull(rule);
        var lines = new List<TaxSwissInterestLineDto>();
        foreach (var item in installments)
        {
            var due = item.DueDate;
            if (item.PaymentDate is { } early && item.PaidAmount > 0m && early < due)
            {
                var days = due.DayNumber - early.DayNumber;
                lines.Add(new TaxSwissInterestLineDto(due, Remunerative, days, Interest(item.PaidAmount, rule.RemunerativeRate, days, rule.DayBasis)));
            }

            var paidLate = item.PaymentDate is { } late && late > due ? Math.Min(item.BilledAmount, item.PaidAmount) : 0m;
            (decimal Base, int Days)[] bases =
            [
                (paidLate, item.PaymentDate is { } paid ? paid.DayNumber - due.DayNumber - rule.GraceDays : 0),
                (Math.Max(0m, item.BilledAmount - item.PaidAmount), asOf.DayNumber - due.DayNumber - rule.GraceDays),
            ];
            lines.AddRange(bases
                .Where(b => b.Base > 0m && b.Days > 0)
                .Select(b => new TaxSwissInterestLineDto(due, Late, b.Days, Interest(b.Base, rule.DefaultRate, b.Days, rule.DayBasis))));
        }

        return new TaxSwissInterestResult(
            lines.Where(l => string.Equals(l.Kind, Remunerative, StringComparison.Ordinal)).Sum(l => l.Amount),
            lines.Where(l => string.Equals(l.Kind, Late, StringComparison.Ordinal)).Sum(l => l.Amount),
            lines);
    }

    private static decimal Interest(decimal amount, decimal percent, int days, int basis) =>
        Math.Round(amount * percent * days / (100m * basis), 2, MidpointRounding.AwayFromZero);
}
