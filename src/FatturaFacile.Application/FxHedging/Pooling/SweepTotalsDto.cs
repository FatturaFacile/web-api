// <copyright file="SweepTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The totals of a sweep.</summary>
public sealed record SweepTotalsDto
{
    /// <summary>Gets the total paid up to the master account.</summary>
    public decimal UpstreamTotal { get; init; }

    /// <summary>Gets the total funded down to the participants.</summary>
    public decimal DownstreamTotal { get; init; }

    /// <summary>Gets the net amount that reaches the master account.</summary>
    public decimal NetToMaster { get; init; }

    /// <summary>Gets the balance of the master account before the sweep.</summary>
    public decimal MasterBalanceBefore { get; init; }

    /// <summary>Gets the balance of the master account after the sweep.</summary>
    public decimal MasterBalanceAfter { get; init; }

    /// <summary>Gets the net interest of the day of all participants.</summary>
    public decimal DailyInterestNet { get; init; }
}
