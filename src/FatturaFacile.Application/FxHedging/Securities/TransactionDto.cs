// <copyright file="TransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>A movement of the securities ledger.</summary>
public sealed record TransactionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position.</summary>
    public Guid HoldingId { get; init; }

    /// <summary>Gets the type of movement.</summary>
    public string TransactionType { get; init; } = string.Empty;

    /// <summary>Gets the trade date.</summary>
    public DateOnly TradeDate { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the price.</summary>
    public decimal Price { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the fees.</summary>
    public decimal Fees { get; init; }

    /// <summary>Gets the accrued interest paid or received.</summary>
    public decimal AccruedInterest { get; init; }

    /// <summary>Gets the withholding tax.</summary>
    public decimal WithholdingTax { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the realised result.</summary>
    public decimal RealizedPnl { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
