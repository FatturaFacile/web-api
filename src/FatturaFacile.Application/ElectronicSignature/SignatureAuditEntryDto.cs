// <copyright file="SignatureAuditEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>An entry of the audit trail of an envelope.</summary>
public sealed class SignatureAuditEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the trail.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the event.</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>Gets the kind of actor.</summary>
    public string ActorType { get; init; } = string.Empty;

    /// <summary>Gets the actor.</summary>
    public string? ActorId { get; init; }

    /// <summary>Gets the recipient the entry is about.</summary>
    public Guid? RecipientId { get; init; }

    /// <summary>Gets the network address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the browser.</summary>
    public string? UserAgent { get; init; }

    /// <summary>Gets the details.</summary>
    public JsonElement? Metadata { get; init; }

    /// <summary>Gets the SHA-256 of the document at that moment.</summary>
    public string? DocumentSha256 { get; init; }

    /// <summary>Gets the receipt of the certification authority.</summary>
    public string? Receipt { get; init; }

    /// <summary>Gets a value indicating whether a time stamp token is attached.</summary>
    public bool HasTimestampToken { get; init; }

    /// <summary>Gets the hash of the previous entry.</summary>
    public string PreviousHash { get; init; } = string.Empty;

    /// <summary>Gets the hash of this entry.</summary>
    public string EntryHash { get; init; } = string.Empty;

    /// <summary>Gets when the event happened.</summary>
    public DateTime OccurredAt { get; init; }
}
