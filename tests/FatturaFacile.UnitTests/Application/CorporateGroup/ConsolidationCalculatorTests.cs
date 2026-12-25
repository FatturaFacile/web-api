// <copyright file="ConsolidationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Domain.CorporateGroup;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class ConsolidationCalculatorTests
{
    private static readonly ConsolidationAccount Bank = new("1000", "Bank", "asset", "debit");
    private static readonly ConsolidationAccount Payable = new("2300", "Payable", "liability", "credit");
    private static readonly ConsolidationAccount Revenue = new("4100", "Revenue", "revenue", "credit");
    private static readonly ConsolidationAccount Capital = new("2800", "Capital", "equity", "credit");
    private static readonly ConsolidationAccount Cost = new("5100", "Cost", "cogs", "debit");

    [Fact]
    public void Calculate_AppliesTheShares_AndRemovesTheOffsets()
    {
        var (full, part) = (Guid.NewGuid(), Guid.NewGuid());
        var run = new CorporateConsolidationRun();
        var transaction = Guid.NewGuid();

        var (lines, eliminations) = ConsolidationCalculator.Calculate(
            run,
            new Dictionary<Guid, decimal> { [full] = 1m, [part] = 0.5m },
            [
                new ConsolidationPosting(full, Bank, 100m, 0m),
                new ConsolidationPosting(full, Revenue, 0m, 100m),
                new ConsolidationPosting(part, Cost, 40m, 0m),
                new ConsolidationPosting(part, Payable, 0m, 40m),
                new ConsolidationPosting(part, Bank, 10m, 0m),
                new ConsolidationPosting(part, Capital, 0m, 10m),
            ],
            [
                new ConsolidationOffset("receivable_payable", transaction, Payable, Bank, 20m, "IC"),
                new ConsolidationOffset("revenue_expense", transaction, Revenue, Cost, 0m, "nothing"),
            ]);

        var bank = lines.Single(l => string.Equals(l.AccountCode, "1000", StringComparison.Ordinal));
        Assert.Equal(105m, bank.AggregatedDebit);
        Assert.Equal(20m, bank.EliminationCredit);
        Assert.Equal(20m, bank.ConsolidatedCredit);
        Assert.Equal(2, bank.CompanyBreakdown.Count);
        Assert.Equal(["1000", "2300", "2800", "4100", "5100"], lines.Select(l => l.AccountCode));
        Assert.Equal("receivable_payable", Assert.Single(eliminations).EliminationType);
        Assert.Equal(100m, run.TotalRevenue);
        Assert.Equal(20m, run.TotalExpenses);
        Assert.Equal(85m, run.TotalAssets);
        Assert.Equal(0m, run.TotalLiabilities);
        Assert.Equal(5m, run.TotalEquity);
        Assert.True(ConsolidationCalculator.IsBalanced(run));
    }

    [Fact]
    public void IsBalanced_IsFalse_WhenTheAssetsDiffer() =>
        Assert.False(ConsolidationCalculator.IsBalanced(new CorporateConsolidationRun { TotalAssets = 1m }));
}
