// <copyright file="DssPeriodFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The figures of a period, or of the budget of one (without balances).</summary>
public sealed record DssPeriodFigures
{
    /// <summary>Gets the revenue.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the cost of goods sold.</summary>
    public decimal Cogs { get; init; }

    /// <summary>Gets the operating expense.</summary>
    public decimal Opex { get; init; }

    /// <summary>Gets the net cash flow.</summary>
    public decimal NetCashFlow { get; init; }

    /// <summary>Gets the days.</summary>
    public int Days { get; init; }

    /// <summary>Gets the closing inventory.</summary>
    public decimal InventoryBalance { get; init; }

    /// <summary>Gets the working capital; absent for a budget.</summary>
    public DssWorkingCapitalDto? WorkingCapital { get; init; }

    /// <summary>Gets a value indicating whether a budget was found.</summary>
    public bool BudgetFound { get; init; }

    /// <summary>Gets the gross margin percentage.</summary>
    public decimal GrossMarginPct => DssLedgerMath.Percent(Revenue - Cogs, Revenue);

    /// <summary>Gets the earnings before interest, tax, depreciation and amortization.</summary>
    public decimal Ebitda => Revenue - Cogs - Opex;

    /// <summary>The figures of a range of the ledger.</summary>
    /// <param name="facts">The facts.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The figures.</returns>
    public static DssPeriodFigures Of(IReadOnlyList<DssFact> facts, DateOnly from, DateOnly to)
    {
        var days = to.DayNumber - from.DayNumber + 1;
        var movements = DssLedgerMath.Movements(facts, from, to);
        var balances = DssLedgerMath.Movements(facts, DateOnly.MinValue, to);

        return new DssPeriodFigures
        {
            Revenue = movements.Revenue,
            Cogs = movements.Cogs,
            Opex = movements.Opex,
            NetCashFlow = movements.Cash,
            Days = days,
            InventoryBalance = balances.Inventory,
            WorkingCapital = DssCashConversion.Calculate(balances, movements, days),
        };
    }
}
