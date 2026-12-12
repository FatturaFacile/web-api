// <copyright file="DossierEffectDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The effect of a protest case.</summary>
public sealed record DossierEffectDto
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the protocol number.</summary>
    public string ProtocolNumber { get; init; } = string.Empty;

    /// <summary>Gets the instrument number.</summary>
    public string EffectNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind of instrument.</summary>
    public string EffectType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the drawee.</summary>
    public string? DraweeName { get; init; }
}
