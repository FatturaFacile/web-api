// <copyright file="IntercompanySyncEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An entry of the log of a transaction.
/// </summary>
public sealed record IntercompanySyncEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the transaction.</summary>
    public Guid TransactionId { get; init; }

    /// <summary>Gets the event code.</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the message.</summary>
    public string? MessageKey { get; init; }

    /// <summary>Gets the details.</summary>
    public System.Text.Json.JsonElement Context { get; init; }

    /// <summary>Gets the amount.</summary>
    public string? Amount { get; init; }

    /// <summary>Gets the time.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid? UserId { get; init; }
}
