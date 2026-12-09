// <copyright file="EntryMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// A movement of a ledger entry.
/// </summary>
/// <param name="Kind">The kind of movement.</param>
/// <param name="Amount">The signed change of the payable amount, as text with two decimals.</param>
/// <param name="OccurredOn">The day of the change.</param>
/// <param name="Note">The note.</param>
public sealed record EntryMovementDto(string Kind, string Amount, DateOnly OccurredOn, string? Note)
{
    /// <summary>Builds the answer for a movement.</summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The answer.</returns>
    public static EntryMovementDto From(EntryMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new EntryMovementDto(movement.Kind, DecimalText.Format(movement.Amount, DecimalText.AmountScale), movement.OccurredOn, movement.Note);
    }
}
