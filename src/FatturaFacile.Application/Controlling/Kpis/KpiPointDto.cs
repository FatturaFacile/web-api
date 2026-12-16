// <copyright file="KpiPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>The ratios of one snapshot.</summary>
public sealed record KpiPointDto
{
    /// <summary>Gets the date of the snapshot.</summary>
    public DateOnly SnapshotDate { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public int FiscalMonth { get; init; }

    /// <summary>Gets the days of the month.</summary>
    public int DaysInPeriod { get; init; }

    /// <summary>Gets the accounts receivable.</summary>
    public decimal AccountsReceivable { get; init; }

    /// <summary>Gets the accounts payable.</summary>
    public decimal AccountsPayable { get; init; }

    /// <summary>Gets the value of the inventory.</summary>
    public decimal Inventory { get; init; }

    /// <summary>Gets the cash and bank balance.</summary>
    public decimal Cash { get; init; }

    /// <summary>Gets the overdue receivables.</summary>
    public decimal OverdueReceivables { get; init; }

    /// <summary>Gets the overdue share of the receivables.</summary>
    public decimal OverdueReceivablesPercent { get; init; }

    /// <summary>Gets the days sales outstanding.</summary>
    public decimal Dso { get; init; }

    /// <summary>Gets the days payable outstanding.</summary>
    public decimal Dpo { get; init; }

    /// <summary>Gets the days inventory outstanding.</summary>
    public decimal Dio { get; init; }

    /// <summary>Gets the inventory turnover.</summary>
    public decimal InventoryTurnover { get; init; }

    /// <summary>Gets the net working capital.</summary>
    public decimal Ccn { get; init; }

    /// <summary>Gets the cash conversion cycle.</summary>
    public decimal Ccc { get; init; }

    /// <summary>Gets the ratios that have an empty denominator.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];
}
