// <copyright file="DiscountListItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>An effect of a presentation list with its terms.</summary>
public sealed record DiscountListItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the effect.</summary>
    public Guid EffectId { get; init; }

    /// <summary>Gets the protocol number of the effect.</summary>
    public string? ProtocolNumber { get; init; }

    /// <summary>Gets the number of the effect.</summary>
    public string? EffectNumber { get; init; }

    /// <summary>Gets the instrument.</summary>
    public string? EffectType { get; init; }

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

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
