// <copyright file="LmAccrualRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The result of a monthly accrual run.</summary>
public sealed record LmAccrualRunDto
{
    /// <summary>Gets the ledgers that were processed.</summary>
    public int ProcessedLedgers { get; init; }

    /// <summary>Gets the ledgers.</summary>
    public IReadOnlyList<LmLedgerDto> Ledgers { get; init; } = [];
}
