// <copyright file="ScalarMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A movement of the intercompany current account in a scalar statement.</summary>
public sealed record ScalarMovementDto
{
    /// <summary>Gets the value date.</summary>
    public DateOnly ValueDate { get; init; }

    /// <summary>Gets the amount of the movement.</summary>
    public decimal MovementAmount { get; init; }

    /// <summary>Gets the balance after the movement.</summary>
    public decimal BalanceAfter { get; init; }

    /// <summary>Gets the type of the movement: "sweep" or "liquidation".</summary>
    public string EntryType { get; init; } = string.Empty;
}
