// <copyright file="PecReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>A receipt of a certified e-mail notice.</summary>
public sealed record PecReceiptDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind, one of the receipt kinds.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the Message-ID of the receipt.</summary>
    public string? MessageId { get; init; }

    /// <summary>Gets when the receipt arrived.</summary>
    public DateTime ReceivedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
