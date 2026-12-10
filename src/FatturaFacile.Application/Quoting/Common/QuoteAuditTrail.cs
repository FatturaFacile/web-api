// <copyright file="QuoteAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quoting.Common;

/// <summary>
/// The tamper-evident event trail of a quote (Laravel "QuoteAuditTrail"): every event carries the hash of the previous one,
/// so a change or a removal in the middle of the chain is detected.
/// </summary>
/// <param name="events">The audit events.</param>
/// <param name="clock">The clock.</param>
public sealed class QuoteAuditTrail(IRepository<CpqAuditEvent> events, IDateTimeProvider clock)
{
    private const string EmptyPayload = "[]";

    private readonly Dictionary<Guid, (int Sequence, string Hash)> _last = [];

    /// <summary>
    /// Appends an event to the chain of a quote; the caller saves the unit of work.
    /// </summary>
    /// <param name="quote">The quote revision.</param>
    /// <param name="eventName">The event name.</param>
    /// <param name="actor">The acting user or customer.</param>
    /// <param name="ipAddress">The address the action came from.</param>
    /// <param name="payload">The event data, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event.</returns>
    public Task<CpqAuditEvent> RecordAsync(CpqQuote quote, string eventName, string? actor, string? ipAddress, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);
        return RecordCoreAsync(quote, eventName, actor, ipAddress, payload, cancellationToken);
    }

    /// <summary>
    /// Checks the whole chain of a quote.
    /// </summary>
    /// <param name="quote">The quote revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when no event was altered, removed or reordered.</returns>
    public Task<bool> VerifyAsync(CpqQuote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return VerifyCoreAsync(quote, cancellationToken);
    }

    private static string Hash(string? previous, int sequence, string eventName, string? actor, string? ipAddress, string payload, DateTime occurredAt)
    {
        var text = string.Join(
            '|',
            previous ?? string.Empty,
            sequence.ToString(CultureInfo.InvariantCulture),
            eventName,
            actor ?? string.Empty,
            ipAddress ?? string.Empty,
            payload,
            occurredAt.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private async Task<CpqAuditEvent> RecordCoreAsync(CpqQuote quote, string eventName, string? actor, string? ipAddress, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        if (!_last.TryGetValue(quote.Id, out var last))
        {
            var stored = await events.ListAsync(e => e.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
            var tail = stored.OrderByDescending(e => e.Sequence).FirstOrDefault();
            last = tail is null ? (0, string.Empty) : (tail.Sequence, tail.EventHash);
        }

        var previous = last.Hash.Length == 0 ? null : last.Hash;
        var sequence = last.Sequence + 1;
        var occurredAt = clock.UtcNow;
        occurredAt = new DateTime(occurredAt.Ticks - (occurredAt.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
        var json = payload is { Count: > 0 } ? QuoteJson.Write(payload) : EmptyPayload;
        var hash = Hash(previous, sequence, eventName, actor, ipAddress, json, occurredAt);
        var audit = new CpqAuditEvent(quote.Id, sequence, eventName, actor, ipAddress, json, previous, hash, occurredAt);
        audit.AssignTenant(quote.TenantId);
        await events.AddAsync(audit, cancellationToken).ConfigureAwait(false);
        _last[quote.Id] = (sequence, hash);
        return audit;
    }

    private async Task<bool> VerifyCoreAsync(CpqQuote quote, CancellationToken cancellationToken)
    {
        var stored = await events.ListAsync(e => e.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        string? previous = null;
        foreach (var audit in stored.OrderBy(e => e.Sequence))
        {
            var expected = Hash(previous, audit.Sequence, audit.EventName, audit.Actor, audit.IpAddress, audit.Payload ?? EmptyPayload, audit.OccurredAt);
            if (!string.Equals(audit.PreviousHash, previous, StringComparison.Ordinal) || !CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(audit.EventHash)))
            {
                return false;
            }

            previous = audit.EventHash;
        }

        return true;
    }
}
