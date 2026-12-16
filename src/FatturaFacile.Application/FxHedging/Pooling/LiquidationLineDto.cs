// <copyright file="LiquidationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A note of a posted liquidation.</summary>
public sealed record LiquidationLineDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the type of the note.</summary>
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

    /// <summary>Gets the net interest.</summary>
    public decimal NetInterest { get; init; }

    /// <summary>Gets the withholding tax.</summary>
    public decimal WithholdingTaxAmount { get; init; }

    /// <summary>Gets the safe harbour status.</summary>
    public string SafeHarbourStatus { get; init; } = string.Empty;

    /// <summary>Gets the verdicts of the legs.</summary>
    public JsonElement? SafeHarbourDetail { get; init; }
}
