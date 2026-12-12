// <copyright file="EffectRenewalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A renewal of an effect.</summary>
public sealed record EffectRenewalDto
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol number.</summary>
    public string ProtocolNumber { get; init; } = string.Empty;

    /// <summary>Gets the instrument number.</summary>
    public string EffectNumber { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
