// <copyright file="ExpensePerDiemReductions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The reductions and the totals that the Italian and the Swiss per-diem rules share.</summary>
public static class ExpensePerDiemReductions
{
    private const int Parts = 3;

    /// <summary>Takes a third of the daily limit away for the meals and a third for the lodging that are reimbursed.</summary>
    /// <param name="dailyLimit">The daily limit.</param>
    /// <param name="meals">True when the meals are reimbursed.</param>
    /// <param name="lodging">True when the lodging is reimbursed.</param>
    /// <returns>The reduced limit, never below zero.</returns>
    public static decimal Apply(decimal dailyLimit, bool meals, bool lodging)
    {
        var third = ExpenseMoney.Round(dailyLimit / Parts);
        var limit = dailyLimit;
        foreach (var reimbursed in new[] { meals, lodging })
        {
            if (reimbursed)
            {
                limit -= third;
            }
        }

        return limit < 0m ? 0m : limit;
    }

    /// <summary>Builds the allowance from the limits.</summary>
    /// <param name="facts">The facts of the trip.</param>
    /// <param name="baseLimit">The daily limit before the reductions.</param>
    /// <param name="effectiveLimit">The daily limit after the reductions.</param>
    /// <param name="defaultRate">The rate when the employee names none.</param>
    /// <returns>The allowance.</returns>
    public static ExpensePerDiemResult Result(ExpensePerDiemFacts facts, decimal baseLimit, decimal effectiveLimit, decimal defaultRate)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var rate = facts.RatePerDay is { } asked ? ExpenseMoney.Round(asked) : defaultRate;
        var gross = ExpenseMoney.Round(rate * facts.DaysCount);
        var limitTotal = ExpenseMoney.Round(effectiveLimit * facts.DaysCount);
        var taxFree = Math.Min(gross, limitTotal);
        var excess = gross - taxFree;
        var reductions = ExpenseMoney.Round((baseLimit - effectiveLimit) * facts.DaysCount);
        List<ExpensePerDiemWarning> warnings = [];
        if (excess > 0m)
        {
            warnings.Add(new ExpensePerDiemWarning(
                "taxable_per_diem_excess",
                new Dictionary<string, string>(StringComparer.Ordinal) { ["excess"] = ExpenseMoney.Text(excess), ["daily_limit"] = ExpenseMoney.Text(effectiveLimit) }));
        }

        return new ExpensePerDiemResult(rate, gross, effectiveLimit, taxFree, excess, reductions, warnings);
    }

    /// <summary>Tells whether the method is the analytic one, which pays no flat allowance.</summary>
    /// <param name="method">The method.</param>
    /// <returns>True for analytic.</returns>
    public static bool IsAnalytic(string method) => string.Equals(method, ExpenseAllowanceMethods.Analytic, StringComparison.Ordinal);

    /// <summary>Tells whether the method is the mixed one, which reduces the limit.</summary>
    /// <param name="method">The method.</param>
    /// <returns>True for mixed.</returns>
    public static bool IsMixed(string method) => string.Equals(method, ExpenseAllowanceMethods.Mixed, StringComparison.Ordinal);
}
