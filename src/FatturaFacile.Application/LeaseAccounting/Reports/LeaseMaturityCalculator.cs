// <copyright file="LeaseMaturityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Domain.LeaseAccounting;

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>Computes the maturity of one lease and the sums of a section.</summary>
public static class LeaseMaturityCalculator
{
    /// <summary>The maturity of a measured lease from the schedule in force.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="lines">The rows in force, in period order.</param>
    /// <param name="asOf">The date.</param>
    /// <returns>The row.</returns>
    public static LeaseMaturityRowDto Row(LeaseContract contract, IReadOnlyList<LeaseScheduleLine> lines, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(lines);
        var advance = string.Equals(contract.PaymentTiming, LeaseCatalog.Advance, StringComparison.Ordinal);
        var due = lines.Where(l => l.Payment > 0m).Select(l => (Date: advance ? l.PeriodStart : l.PeriodEnd, Amount: l.Payment));
        var (first, second, third) = Buckets(due, asOf);
        var liability = At(lines, asOf, lines.Count > 0 ? lines[0].OpeningLiability : 0m, l => l.ClosingLiability);
        var inTwelveMonths = At(lines, asOf.AddYears(1), lines.Count > 0 ? lines[0].OpeningLiability : 0m, l => l.ClosingLiability);
        var undiscounted = first + second + third;
        return new LeaseMaturityRowDto
        {
            ContractId = contract.Id,
            Number = contract.Number,
            Title = contract.Title,
            LessorName = contract.LessorName,
            AssetClass = contract.AssetClass,
            AccountingStandard = contract.AccountingStandard,
            Currency = contract.Currency,
            WithinOneYear = LeaseMoney.Text(first),
            OneToFiveYears = LeaseMoney.Text(second),
            OverFiveYears = LeaseMoney.Text(third),
            TotalUndiscounted = LeaseMoney.Text(undiscounted),
            TotalDiscounted = LeaseMoney.Text(liability),
            UnearnedInterest = LeaseMoney.Text(undiscounted - liability),
            CurrentLiability = LeaseMoney.Text(liability - inTwelveMonths),
            NonCurrentLiability = LeaseMoney.Text(inTwelveMonths),
            RouCarryingAmount = LeaseMoney.Text(At(lines, asOf, lines.Count > 0 ? lines[0].RouOpening : 0m, l => l.RouClosing)),
        };
    }

    /// <summary>The remaining payments of an exempt lease, from its terms: it has no schedule.</summary>
    /// <param name="contract">The lease.</param>
    /// <param name="asOf">The date.</param>
    /// <returns>The amounts by maturity.</returns>
    public static IEnumerable<(DateOnly Date, decimal Amount)> ExemptPayments(LeaseContract contract, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var terms = LeaseMeasurer.Terms(contract, contract.PaymentAmount) with { PurchaseOptionPrice = null };
        return LeaseCalculator.PaymentPlan(terms, 1, LeaseMeasurer.EffectiveTerm(contract))
            .SelectMany(p => new (DateOnly Date, decimal Amount)[]
            {
                (contract.CommencementDate.AddMonths(p.Period - 1), p.Advance),
                (contract.CommencementDate.AddMonths(p.Period).AddDays(-1), p.Arrears),
            })
            .Where(p => p.Amount > 0m && p.Date > asOf);
    }

    /// <summary>Splits the payments still to be made into within one year, one to five years and later.</summary>
    /// <param name="payments">The payments.</param>
    /// <param name="asOf">The date.</param>
    /// <returns>The three sums.</returns>
    public static (decimal WithinOneYear, decimal OneToFiveYears, decimal OverFiveYears) Buckets(IEnumerable<(DateOnly Date, decimal Amount)> payments, DateOnly asOf)
    {
        var open = payments.Where(p => p.Date > asOf).ToList();
        var oneYear = asOf.AddYears(1);
        var fiveYears = asOf.AddYears(5);
        return (
            open.Where(p => p.Date <= oneYear).Sum(p => p.Amount),
            open.Where(p => p.Date > oneYear && p.Date <= fiveYears).Sum(p => p.Amount),
            open.Where(p => p.Date > fiveYears).Sum(p => p.Amount));
    }

    /// <summary>The sums of the rows of a section.</summary>
    /// <param name="rows">The rows.</param>
    /// <returns>The sums.</returns>
    public static LeaseMaturityTotalsDto Totals(IReadOnlyList<LeaseMaturityRowDto> rows)
    {
        string Sum(Func<LeaseMaturityRowDto, string> column) =>
            LeaseMoney.Text(rows.Sum(r => decimal.Parse(column(r), CultureInfo.InvariantCulture)));

        return new LeaseMaturityTotalsDto
        {
            WithinOneYear = Sum(r => r.WithinOneYear),
            OneToFiveYears = Sum(r => r.OneToFiveYears),
            OverFiveYears = Sum(r => r.OverFiveYears),
            TotalUndiscounted = Sum(r => r.TotalUndiscounted),
            TotalDiscounted = Sum(r => r.TotalDiscounted),
            UnearnedInterest = Sum(r => r.UnearnedInterest),
            CurrentLiability = Sum(r => r.CurrentLiability),
            NonCurrentLiability = Sum(r => r.NonCurrentLiability),
            RouCarryingAmount = Sum(r => r.RouCarryingAmount),
        };
    }

    private static decimal At(IReadOnlyList<LeaseScheduleLine> lines, DateOnly date, decimal opening, Func<LeaseScheduleLine, decimal> closing) =>
        lines.LastOrDefault(l => l.PeriodEnd <= date) is { } line ? closing(line) : opening;
}
