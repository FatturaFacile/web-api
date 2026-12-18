// <copyright file="AttAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The result of a manual posting.</summary>
public sealed record AttAdjustmentDto
{
    /// <summary>Gets the posting.</summary>
    public AttTimeBankTransactionDto Transaction { get; init; } = new();

    /// <summary>Gets the balances after the posting.</summary>
    public AttTimeBankLedgerDto Ledger { get; init; } = new();
}
