// <copyright file="SweepTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The transfer of a participant in the result of a sweep.</summary>
public sealed record SweepTransferDto
{
    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the balance of the account before the sweep.</summary>
    public decimal BalanceBefore { get; init; }

    /// <summary>Gets the amount transferred, positive upstream.</summary>
    public decimal TransferAmount { get; init; }

    /// <summary>Gets the balance of the account after the sweep.</summary>
    public decimal BalanceAfter { get; init; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the offset is virtual.</summary>
    public bool IsVirtual { get; init; }

    /// <summary>Gets the IBAN of the account of the participant.</summary>
    public string? AccountIban { get; init; }

    /// <summary>Gets the intercompany balance before the sweep.</summary>
    public decimal IntercompanyBalanceBefore { get; init; }

    /// <summary>Gets the movement of the intercompany account.</summary>
    public decimal IntercompanyMovement { get; init; }

    /// <summary>Gets the intercompany balance after the sweep.</summary>
    public decimal IntercompanyBalanceAfter { get; init; }

    /// <summary>Gets the rate applied to the intercompany balance, in percent; <see langword="null"/> when the balance is zero.</summary>
    public decimal? AppliedRate { get; init; }

    /// <summary>Gets the interest of the day on the intercompany balance.</summary>
    public decimal DailyInterest { get; init; }

    /// <summary>Gets the safe harbour status of the rate.</summary>
    public string SafeHarbourStatus { get; init; } = string.Empty;

    /// <summary>Gets the safe harbour verdict, when the participant has an intercompany balance.</summary>
    public SafeHarbourVerdictDto? SafeHarbour { get; init; }
}
