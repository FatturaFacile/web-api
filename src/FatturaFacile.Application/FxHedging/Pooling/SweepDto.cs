// <copyright file="SweepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A row of the daily sweep journal of a pool.</summary>
public sealed record SweepDto
{
    /// <summary>Gets the row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the run of the sweep.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the day of the sweep.</summary>
    public DateOnly SweepDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the direction of the transfer.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the offset is virtual.</summary>
    public bool IsVirtual { get; init; }

    /// <summary>Gets the balance of the account before the sweep.</summary>
    public decimal BalanceBefore { get; init; }

    /// <summary>Gets the amount transferred.</summary>
    public decimal TransferAmount { get; init; }

    /// <summary>Gets the balance of the account after the sweep.</summary>
    public decimal BalanceAfter { get; init; }

    /// <summary>Gets the rate applied to the intercompany position, in percent.</summary>
    public decimal? AppliedRate { get; init; }

    /// <summary>Gets the safe harbour status.</summary>
    public string SafeHarbourStatus { get; init; } = string.Empty;

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
