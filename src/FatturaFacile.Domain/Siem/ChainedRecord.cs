// <copyright file="ChainedRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Siem;

/// <summary>
/// An append-only record of a SHA-256 hash chain, one chain per tenant plus one global chain for the records of no tenant:
/// each record stores the hash of the previous one and its own, computed over its canonical payload.
/// </summary>
public abstract class ChainedRecord : IEntity, ITenantlessRecordEntity
{
    /// <summary>The chain of the records that belong to no tenant.</summary>
    public const string GlobalChain = "global";

    /// <summary>The previous hash of the first record of a chain.</summary>
    public const string Genesis = "0000000000000000000000000000000000000000000000000000000000000000";

    /// <summary>The length of a hash in hexadecimal.</summary>
    public const int HashLength = 64;

    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the tenant; <see langword="null"/> for the global chain.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the key of the chain.</summary>
    public string ChainKey { get; set; } = GlobalChain;

    /// <summary>Gets or sets the position in the chain, from 1.</summary>
    public long ChainSequence { get; set; }

    /// <summary>Gets or sets the hash of the previous record.</summary>
    public string PreviousHash { get; set; } = Genesis;

    /// <summary>Gets or sets the hash of this record.</summary>
    public string ImmutableHash { get; set; } = Genesis;

    /// <summary>Gets or sets the instant of the event (UTC, microsecond precision).</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Formats an instant the way the hash covers it.</summary>
    /// <param name="value">The instant (UTC).</param>
    /// <returns>The ISO 8601 text with microseconds.</returns>
    public static string Instant(DateTime value) => value.ToString("yyyy-MM-ddTHH:mm:ss.ffffff'Z'", CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Appends the record after a tail: sets its position and computes its hash.</summary>
    /// <param name="previousSequence">The position of the tail, 0 for an empty chain.</param>
    /// <param name="previousHash">The hash of the tail, or <see cref="Genesis"/>.</param>
    public void Seal(long previousSequence, string previousHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(previousHash);
        ChainKey = TenantId?.ToString("D", CultureInfo.InvariantCulture) ?? GlobalChain;
        ChainSequence = previousSequence + 1;
        PreviousHash = previousHash;
        OccurredAt = new DateTime(OccurredAt.Ticks - (OccurredAt.Ticks % TimeSpan.TicksPerMicrosecond), DateTimeKind.Utc);
        ImmutableHash = ComputeHash();
    }

    /// <summary>Recomputes the hash of the stored content.</summary>
    /// <returns>The SHA-256 of the previous hash followed by the canonical payload, in lowercase hexadecimal.</returns>
    public string ComputeHash()
    {
        var payload = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["id"] = Id,
            ["tenant_id"] = TenantId,
            ["chain_sequence"] = ChainSequence,
            ["occurred_at"] = Instant(OccurredAt),
        };
        AddPayload(payload);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(PreviousHash + JsonSerializer.Serialize(payload))));
    }

    /// <summary>Adds the content of the record to the hashed payload.</summary>
    /// <param name="payload">The canonical payload, sorted by key.</param>
    public abstract void AddPayload(IDictionary<string, object?> payload);
}
