// <copyright file="RecordTransactionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The movement that was booked and the position after it.</summary>
public sealed record RecordTransactionResultDto
{
    /// <summary>Gets the movement.</summary>
    public required TransactionDto Transaction { get; init; }

    /// <summary>Gets the position.</summary>
    public required HoldingDto Holding { get; init; }
}
