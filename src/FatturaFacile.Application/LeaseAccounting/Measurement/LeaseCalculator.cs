// <copyright file="LeaseCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.LeaseAccounting;

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>
/// The arithmetic of lease accounting: payment plan, present value with the effective-rate method, amortisation of the liability
/// and straight-line depreciation of the right-of-use asset. One row per month, interest at the annual rate divided by twelve,
/// each row rounded to two decimals; the residual is absorbed by the interest of the period of the last payment.
/// </summary>
public static class LeaseCalculator
{
    /// <summary>The payment in force at a period, with the annual step-ups since the first period of the version.</summary>
    /// <param name="terms">The terms.</param>
    /// <param name="firstPeriod">The first period of the version.</param>
    /// <param name="period">The period.</param>
    /// <returns>The payment.</returns>
    public static decimal PaymentInForceAt(LeaseTerms terms, int firstPeriod, int period)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var steps = ((period - 1) / 12) - ((firstPeriod - 1) / 12);
        var factor = 1m;
        for (var step = 0; step < steps; step++)
        {
            factor *= 1m + (terms.EscalationRatePercent / 100m);
        }

        return LeaseMoney.Round(terms.PaymentAmount * factor);
    }

    /// <summary>The payments of each month of a version.</summary>
    /// <param name="terms">The terms.</param>
    /// <param name="firstPeriod">The first period.</param>
    /// <param name="lastPeriod">The last period.</param>
    /// <returns>One entry per month.</returns>
    public static IReadOnlyList<LeasePayment> PaymentPlan(LeaseTerms terms, int firstPeriod, int lastPeriod)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var plan = new List<LeasePayment>();
        for (var period = firstPeriod; period <= lastPeriod; period++)
        {
            var amount = PaymentInForceAt(terms, firstPeriod, period);
            var advance = string.Equals(terms.Timing, LeaseCatalog.Advance, StringComparison.Ordinal) && (period - 1) % terms.FrequencyMonths == 0 ? amount : 0m;
            var arrears = string.Equals(terms.Timing, LeaseCatalog.Arrears, StringComparison.Ordinal) && period % terms.FrequencyMonths == 0 ? amount : 0m;
            if (period == lastPeriod && terms.PurchaseOptionPrice is { } option)
            {
                arrears = LeaseMoney.Round(arrears + option);
            }

            plan.Add(new LeasePayment(period, advance, arrears));
        }

        return plan;
    }

    /// <summary>The present value, at the first period of the plan, of every payment.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="annualRatePercent">The discount rate.</param>
    /// <returns>The present value.</returns>
    public static decimal PresentValue(IReadOnlyList<LeasePayment> plan, decimal annualRatePercent)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var growth = 1m + (annualRatePercent / 1200m);
        var factorAtStart = 1m;
        var total = 0m;
        foreach (var payment in plan)
        {
            var factorAtEnd = factorAtStart / growth;
            total += (payment.Advance * factorAtStart) + (payment.Arrears * factorAtEnd);
            factorAtStart = factorAtEnd;
        }

        return LeaseMoney.Round(total);
    }

    /// <summary>The undiscounted sum of the payments.</summary>
    /// <param name="plan">The plan.</param>
    /// <returns>The sum.</returns>
    public static decimal TotalPayments(IReadOnlyList<LeasePayment> plan) => LeaseMoney.Round(plan.Sum(p => p.Advance + p.Arrears));

    /// <summary>
    /// The months of depreciation: the remaining term, or the remaining useful life when ownership is expected (IFRS 16.32).
    /// </summary>
    /// <param name="firstPeriod">The first period.</param>
    /// <param name="lastPeriod">The last period.</param>
    /// <param name="usefulLifeMonths">The useful life of the asset.</param>
    /// <param name="ownershipExpected">Whether the purchase option is reasonably certain.</param>
    /// <returns>The months.</returns>
    public static int DepreciationMonths(int firstPeriod, int lastPeriod, int? usefulLifeMonths, bool ownershipExpected)
    {
        var leaseMonths = lastPeriod - firstPeriod + 1;
        return ownershipExpected && usefulLifeMonths is { } life ? Math.Max(leaseMonths, life - (firstPeriod - 1)) : leaseMonths;
    }

    /// <summary>The monthly rows of the liability and of the asset.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="opening">The figures the schedule starts from.</param>
    /// <returns>The rows, not attached to a lease or version yet.</returns>
    public static IReadOnlyList<LeaseScheduleLine> BuildLines(IReadOnlyList<LeasePayment> plan, LeaseOpening opening)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(opening);
        var monthlyRate = opening.AnnualRatePercent / 1200m;
        var lastPayment = plan.LastOrDefault(p => p.Advance > 0m || p.Arrears > 0m)?.Period ?? plan[0].Period;
        var monthlyDepreciation = LeaseMoney.Round(opening.RightOfUse / Math.Max(1, opening.DepreciationMonths));
        var liability = opening.Liability;
        var asset = opening.RightOfUse;
        var lines = new List<LeaseScheduleLine>(plan.Count);
        foreach (var payment in plan)
        {
            var baseAmount = liability - payment.Advance;
            var interest = LeaseMoney.Round(baseAmount * monthlyRate);
            var closing = baseAmount + interest - payment.Arrears;
            if (payment.Period == lastPayment)
            {
                interest = LeaseMoney.Round(interest - closing);
                closing = 0m;
            }

            var position = payment.Period - plan[0].Period + 1;
            var depreciation = Math.Min(asset, Depreciation(position, opening.DepreciationMonths, monthlyDepreciation, asset));
            var paid = LeaseMoney.Round(payment.Advance + payment.Arrears);
            lines.Add(new LeaseScheduleLine
            {
                PeriodNumber = payment.Period,
                PeriodStart = opening.Commencement.AddMonths(payment.Period - 1),
                PeriodEnd = opening.Commencement.AddMonths(payment.Period).AddDays(-1),
                OpeningLiability = LeaseMoney.Round(liability),
                Payment = paid,
                Interest = interest,
                Principal = LeaseMoney.Round(paid - interest),
                ClosingLiability = LeaseMoney.Round(closing),
                RouOpening = LeaseMoney.Round(asset),
                Depreciation = LeaseMoney.Round(depreciation),
                RouClosing = LeaseMoney.Round(asset - depreciation),
            });
            liability = LeaseMoney.Round(closing);
            asset = LeaseMoney.Round(asset - depreciation);
        }

        return lines;
    }

    private static decimal Depreciation(int position, int months, decimal monthly, decimal remaining)
    {
        var last = position == months ? remaining : 0m;
        return position < months ? monthly : last;
    }
}
