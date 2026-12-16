// <copyright file="LiquidationNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The note of a participant in the result of a liquidation.</summary>
public sealed record LiquidationNoteDto
{
    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the type of the note: "credit_note" or "debit_note".</summary>
    public string NoteType { get; init; } = string.Empty;

    /// <summary>Gets the number of the note.</summary>
    public string NoteNumber { get; init; } = string.Empty;

    /// <summary>Gets the credit numbers.</summary>
    public decimal CreditorNumbers { get; init; }

    /// <summary>Gets the debit numbers.</summary>
    public decimal DebtorNumbers { get; init; }

    /// <summary>Gets the lending rate, in percent.</summary>
    public decimal CreditRate { get; init; }

    /// <summary>Gets the borrowing rate, in percent.</summary>
    public decimal DebitRate { get; init; }

    /// <summary>Gets the interest on the credit numbers.</summary>
    public decimal CreditInterest { get; init; }

    /// <summary>Gets the interest on the debit numbers.</summary>
    public decimal DebitInterest { get; init; }

    /// <summary>Gets the net interest, positive when the pool owes the participant.</summary>
    public decimal NetInterest { get; init; }

    /// <summary>Gets the intervals of the quarter.</summary>
    public IReadOnlyList<ScalarIntervalDto> Intervals { get; init; } = [];

    /// <summary>Gets the withholding tax on the net interest.</summary>
    public WithholdingDto WithholdingTax { get; init; } = new();

    /// <summary>Gets the worst safe harbour status of the participant.</summary>
    public string SafeHarbourStatus { get; init; } = string.Empty;

    /// <summary>Gets the safe harbour verdict of each leg that carried a balance, by leg ("lending", "borrowing").</summary>
    public IReadOnlyDictionary<string, SafeHarbourVerdictDto> SafeHarbour { get; init; } = new Dictionary<string, SafeHarbourVerdictDto>(StringComparer.Ordinal);
}
