// <copyright file="TreePoolDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The header of the tree of a pool: its terms and its effective rates.</summary>
public sealed record TreePoolDto
{
    /// <summary>Gets the pool.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code of the pool.</summary>
    public string PoolCode { get; init; } = string.Empty;

    /// <summary>Gets the name of the pool.</summary>
    public string PoolName { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the pooling technique.</summary>
    public string PoolingType { get; init; } = string.Empty;

    /// <summary>Gets the target balance.</summary>
    public decimal TargetBalanceAmount { get; init; }

    /// <summary>Gets the day count convention.</summary>
    public string DayCountConvention { get; init; } = string.Empty;

    /// <summary>Gets the safe harbour enforcement.</summary>
    public string SafeHarbourEnforcement { get; init; } = string.Empty;

    /// <summary>Gets the effective lending rate, in percent.</summary>
    public decimal LendingRate { get; init; }

    /// <summary>Gets the effective borrowing rate, in percent.</summary>
    public decimal BorrowingRate { get; init; }
}
