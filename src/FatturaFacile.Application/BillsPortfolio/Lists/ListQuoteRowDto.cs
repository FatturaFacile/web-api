// <copyright file="ListQuoteRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>One effect of a simulated list.</summary>
public sealed record ListQuoteRowDto
{
    /// <summary>Gets the effect.</summary>
    public Guid EffectId { get; init; }

    /// <summary>Gets the protocol number.</summary>
    public string ProtocolNumber { get; init; } = string.Empty;

    /// <summary>Gets the number.</summary>
    public string EffectNumber { get; init; } = string.Empty;

    /// <summary>Gets the instrument.</summary>
    public string EffectType { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the debtor.</summary>
    public string? DraweeName { get; init; }

    /// <summary>Gets the maturity.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the nominal.</summary>
    public decimal NominalAmount { get; init; }

    /// <summary>Gets the amount drawn on the castelletto.</summary>
    public decimal ExposureAmount { get; init; }

    /// <summary>Gets the bank days.</summary>
    public int BankDays { get; init; }

    /// <summary>Gets the discount interest.</summary>
    public decimal InterestAmount { get; init; }

    /// <summary>Gets the commission.</summary>
    public decimal CommissionAmount { get; init; }

    /// <summary>Gets the net proceeds.</summary>
    public decimal NetAmount { get; init; }
}
