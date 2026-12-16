// <copyright file="SweepResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The result of a daily sweep, executed or simulated.</summary>
public sealed record SweepResultDto
{
    /// <summary>Gets the run; <see langword="null"/> for a simulation.</summary>
    public Guid? RunId { get; init; }

    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the day of the sweep.</summary>
    public DateOnly SweepDate { get; init; }

    /// <summary>Gets a value indicating whether the sweep was only simulated.</summary>
    public bool Simulated { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the pooling technique.</summary>
    public string PoolingType { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the transfer of every participant.</summary>
    public IReadOnlyList<SweepTransferDto> Transfers { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public SweepTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the number of rates outside the safe harbour.</summary>
    public int SafeHarbourBreaches { get; init; }
}
