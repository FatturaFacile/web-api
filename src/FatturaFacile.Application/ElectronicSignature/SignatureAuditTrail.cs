// <copyright file="SignatureAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Writes and checks the immutable audit trail of an envelope. Every entry stores the SHA-256 of the previous one (the hash chain),
/// the UTC time, the actor with network address and browser, the hash of the document at that moment and, when there is one, the
/// receipt of the certification authority and the RFC 3161 time stamp token. The unique key of (envelope, sequence) stops two
/// signers from forking the chain.
/// </summary>
/// <param name="logs">The audit entries.</param>
/// <param name="clock">The clock.</param>
public sealed class SignatureAuditTrail(IRepository<SignatureAuditLog> logs, TimeProvider clock)
{
    private readonly Dictionary<Guid, (int Sequence, string Hash)> _tails = [];

    /// <summary>Computes the hash of the content of an entry, in a canonical form.</summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The lowercase hexadecimal hash.</returns>
    public static string HashOf(SignatureAuditLog entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var text = string.Join(
            '|',
            entry.PreviousHash,
            entry.EnvelopeId.ToString("D", CultureInfo.InvariantCulture),
            entry.RecipientId?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty,
            entry.Sequence.ToString(CultureInfo.InvariantCulture),
            entry.Event,
            entry.ActorType,
            entry.ActorId ?? string.Empty,
            entry.IpAddress ?? string.Empty,
            entry.UserAgent ?? string.Empty,
            entry.DocumentSha256 ?? string.Empty,
            entry.Receipt ?? string.Empty,
            entry.TimestampToken ?? string.Empty,
            entry.OccurredAt.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture),
            entry.MetadataJson ?? "[]");
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Appends an entry; the caller saves it.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="eventName">The event, see <see cref="SignatureAuditEvents"/>.</param>
    /// <param name="actor">Who did it.</param>
    /// <param name="recipientId">The recipient the entry is about.</param>
    /// <param name="metadata">The details.</param>
    /// <param name="documentSha256">The hash of the document at that moment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<SignatureAuditLog> RecordAsync(
        Guid envelopeId,
        string eventName,
        SignatureAuditActor actor,
        Guid? recipientId,
        IReadOnlyDictionary<string, object?>? metadata,
        string? documentSha256,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        return RecordCoreAsync(envelopeId, eventName, actor, recipientId, metadata, documentSha256, cancellationToken);
    }

    /// <summary>Appends an entry without a recipient, a receipt or a document hash.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="eventName">The event.</param>
    /// <param name="actor">Who did it.</param>
    /// <param name="metadata">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<SignatureAuditLog> RecordAsync(
        Guid envelopeId,
        string eventName,
        SignatureAuditActor actor,
        IReadOnlyDictionary<string, object?>? metadata,
        CancellationToken cancellationToken) =>
        RecordAsync(envelopeId, eventName, actor, recipientId: null, metadata, documentSha256: null, cancellationToken);

    /// <summary>Recomputes the chain of an envelope.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when every entry carries the hash of its content, links to the previous one and the sequence has no gap.</returns>
    public async Task<bool> VerifyChainAsync(Guid envelopeId, CancellationToken cancellationToken)
    {
        var entries = await logs.ListAsync(l => l.EnvelopeId == envelopeId, cancellationToken).ConfigureAwait(false);
        var previous = SignatureAuditLog.GenesisHash;
        var expected = 1;
        foreach (var entry in entries.OrderBy(e => e.Sequence))
        {
            if (entry.Sequence != expected
                || !string.Equals(entry.PreviousHash, previous, StringComparison.Ordinal)
                || !string.Equals(entry.EntryHash, HashOf(entry), StringComparison.Ordinal))
            {
                return false;
            }

            previous = entry.EntryHash;
            expected++;
        }

        return true;
    }

    private static string Canonical(IReadOnlyDictionary<string, object?> metadata)
    {
        var node = JsonSerializer.SerializeToNode(metadata) ?? new JsonObject();
        return Sort(node).ToJsonString();
    }

    private static JsonNode Sort(JsonNode node) => node switch
    {
        JsonObject obj => new JsonObject(obj.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => new KeyValuePair<string, JsonNode?>(p.Key, p.Value is null ? null : Sort(p.Value)))),
        JsonArray array => new JsonArray([.. array.Select(item => item is null ? null : Sort(item))]),
        _ => node.DeepClone(),
    };

    private async Task<SignatureAuditLog> RecordCoreAsync(
        Guid envelopeId,
        string eventName,
        SignatureAuditActor actor,
        Guid? recipientId,
        IReadOnlyDictionary<string, object?>? metadata,
        string? documentSha256,
        CancellationToken cancellationToken)
    {
        var (sequence, previous) = await TailAsync(envelopeId, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var entry = new SignatureAuditLog
        {
            EnvelopeId = envelopeId,
            RecipientId = recipientId,
            Sequence = sequence + 1,
            Event = eventName,
            ActorType = actor.Type,
            ActorId = actor.Id,
            IpAddress = actor.Ip,
            UserAgent = actor.UserAgent is { Length: > 500 } agent ? agent[..500] : actor.UserAgent,
            MetadataJson = metadata is { Count: > 0 } ? Canonical(metadata) : null,
            DocumentSha256 = documentSha256,
            PreviousHash = previous,
            OccurredAt = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, DateTimeKind.Utc),
        };
        entry.EntryHash = HashOf(entry);
        await logs.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _tails[envelopeId] = (entry.Sequence, entry.EntryHash);
        return entry;
    }

    private async Task<(int Sequence, string Hash)> TailAsync(Guid envelopeId, CancellationToken cancellationToken)
    {
        if (_tails.TryGetValue(envelopeId, out var cached))
        {
            return cached;
        }

        var entries = await logs.ListAsync(l => l.EnvelopeId == envelopeId, cancellationToken).ConfigureAwait(false);
        var last = entries.OrderByDescending(e => e.Sequence).FirstOrDefault();
        return last is null ? (0, SignatureAuditLog.GenesisHash) : (last.Sequence, last.EntryHash);
    }
}
