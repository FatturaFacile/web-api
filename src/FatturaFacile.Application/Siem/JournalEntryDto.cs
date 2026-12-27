// <copyright file="JournalEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>An entry of the personal data journal.</summary>
public sealed record JournalEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position in the chain.</summary>
    public long ChainSequence { get; init; }

    /// <summary>Gets who acted.</summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>Gets the account that acted.</summary>
    public SiemUserDto? Actor { get; init; }

    /// <summary>Gets the kind of subject.</summary>
    public string SubjectEntityType { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public string? SubjectEntityId { get; init; }

    /// <summary>Gets the operation.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the trace.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the instant.</summary>
    public DateTime OccurredAt { get; init; }

    /// <summary>Gets the hash.</summary>
    public string ImmutableHash { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the content matches the hash.</summary>
    public bool HashVerified { get; init; }
}
