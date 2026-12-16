// <copyright file="FinancialSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>A stored financial snapshot.</summary>
public sealed record FinancialSnapshotDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly SnapshotDate { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public int FiscalMonth { get; init; }

    /// <summary>Gets the accounts receivable.</summary>
    public decimal AccountsReceivableBalance { get; init; }

    /// <summary>Gets the accounts payable.</summary>
    public decimal AccountsPayableBalance { get; init; }

    /// <summary>Gets the value of the inventory.</summary>
    public decimal InventoryValuationBalance { get; init; }

    /// <summary>Gets the net working capital.</summary>
    public decimal NetWorkingCapital { get; init; }
}
