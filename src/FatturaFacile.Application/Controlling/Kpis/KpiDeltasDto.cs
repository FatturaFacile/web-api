// <copyright file="KpiDeltasDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>The changes of the ratios against the previous snapshot.</summary>
public sealed record KpiDeltasDto
{
    /// <summary>Gets the change of the days sales outstanding.</summary>
    public decimal Dso { get; init; }

    /// <summary>Gets the change of the days payable outstanding.</summary>
    public decimal Dpo { get; init; }

    /// <summary>Gets the change of the days inventory outstanding.</summary>
    public decimal Dio { get; init; }

    /// <summary>Gets the change of the inventory turnover.</summary>
    public decimal InventoryTurnover { get; init; }

    /// <summary>Gets the change of the net working capital.</summary>
    public decimal Ccn { get; init; }

    /// <summary>Gets the change of the cash conversion cycle.</summary>
    public decimal Ccc { get; init; }
}
