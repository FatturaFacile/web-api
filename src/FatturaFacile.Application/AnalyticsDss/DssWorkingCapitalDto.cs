// <copyright file="DssWorkingCapitalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Cash conversion cycle and liquidity of a period.</summary>
public sealed record DssWorkingCapitalDto
{
    /// <summary>Gets the days sales outstanding.</summary>
    public decimal DsoDays { get; init; }

    /// <summary>Gets the days inventory outstanding.</summary>
    public decimal DioDays { get; init; }

    /// <summary>Gets the days payables outstanding.</summary>
    public decimal DpoDays { get; init; }

    /// <summary>Gets the cash conversion cycle.</summary>
    public decimal CccDays { get; init; }

    /// <summary>Gets the working capital.</summary>
    public decimal WorkingCapital { get; init; }

    /// <summary>Gets the working capital ratio.</summary>
    public decimal? WorkingCapitalRatio { get; init; }

    /// <summary>Gets the free cash flow.</summary>
    public decimal FreeCashFlow { get; init; }

    /// <summary>Gets the free cash flow over revenue.</summary>
    public decimal? FreeCashFlowYieldPct { get; init; }

    /// <summary>Gets the monthly burn rate.</summary>
    public decimal BurnRateMonthly { get; init; }

    /// <summary>Gets the months of runway.</summary>
    public decimal? RunwayMonths { get; init; }
}
