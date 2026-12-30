// <copyright file="CamtMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>
/// One row of the movements. The rows of an entry always add up to the amount booked by the bank: an entry is split into
/// its transactions only when their amounts reconcile with it.
/// </summary>
public sealed record CamtMovementDto
{
    /// <summary>Gets the number of the row, stable for the same files in the same order.</summary>
    public int Row { get; init; }

    /// <summary>Gets the position of the statement of the row.</summary>
    public int Statement { get; init; }

    /// <summary>Gets the booking day.</summary>
    public DateOnly? BookingDate { get; init; }

    /// <summary>Gets the value day.</summary>
    public DateOnly? ValueDate { get; init; }

    /// <summary>Gets the signed amount: positive is money in.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency of the amount.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the state, see <see cref="CamtMovementStatuses"/>.</summary>
    public string Status { get; init; } = CamtMovementStatuses.Booked;

    /// <summary>Gets a value indicating whether the entry reverses an earlier one.</summary>
    public bool Reversal { get; init; }

    /// <summary>Gets the other party.</summary>
    public string? Counterparty { get; init; }

    /// <summary>Gets the account of the other party.</summary>
    public string? CounterpartyIban { get; init; }

    /// <summary>Gets the remittance information.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the structured creditor reference, without spaces.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the reference of the bank.</summary>
    public string? BankReference { get; init; }

    /// <summary>Gets the number of transactions of the entry of the row.</summary>
    public int Batch { get; init; } = 1;

    /// <summary>Gets the instructed amount of the transaction when it differs from the booked one.</summary>
    public decimal? OriginalAmount { get; init; }

    /// <summary>Gets the currency of <see cref="OriginalAmount"/>.</summary>
    public string? OriginalCurrency { get; init; }
}
