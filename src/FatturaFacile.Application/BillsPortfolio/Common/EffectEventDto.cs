// <copyright file="EffectEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A step of the audit trail of an effect.</summary>
public sealed record EffectEventDto
{
    /// <summary>Gets the event.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after.</summary>
    public string ToStatus { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the figures of the event.</summary>
    public JsonElement? Financials { get; init; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? PrimaNotaId { get; init; }

    /// <summary>Gets the presentation list.</summary>
    public Guid? BillDiscountListId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets when the event happened.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
