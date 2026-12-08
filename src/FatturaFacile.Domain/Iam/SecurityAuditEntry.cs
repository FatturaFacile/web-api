// <copyright file="SecurityAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// An entry of the tamper-evident security audit trail (table "security_audit_entries"): every entry carries the hash
/// of the previous entry of its tenant, so that removing or editing a row breaks the chain.
/// </summary>
public sealed class SecurityAuditEntry : BaseEnterpriseEntity, ITenantlessRecordEntity
{
    /// <summary>
    /// The hash that starts the chain of a tenant.
    /// </summary>
    public const string GenesisHash = "0000000000000000000000000000000000000000000000000000000000000000";

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAuditEntry"/> class.
    /// </summary>
    /// <param name="eventType">The event type, for example "auth.password.changed".</param>
    /// <param name="status">"success" or "failure".</param>
    /// <param name="occurredAt">The instant (UTC).</param>
    public SecurityAuditEntry(string eventType, string status, DateTime occurredAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        EventType = eventType.Trim();
        Status = status.Trim();
        OccurredAt = occurredAt;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the position of the entry in the chain of its tenant.
    /// </summary>
    public long Sequence { get; private set; }

    /// <summary>
    /// Gets the event type.
    /// </summary>
    public string EventType { get; }

    /// <summary>
    /// Gets the outcome, "success" or "failure".
    /// </summary>
    public string Status { get; }

    /// <summary>
    /// Gets the instant of the event (UTC).
    /// </summary>
    public DateTime OccurredAt { get; }

    /// <summary>
    /// Gets the user the event is about.
    /// </summary>
    public Guid? SubjectUserId { get; private set; }

    /// <summary>
    /// Gets the user that performed the action.
    /// </summary>
    public Guid? ActorUserId { get; private set; }

    /// <summary>
    /// Gets the authentication method ("password", "sso", ...).
    /// </summary>
    public string? AuthMethod { get; private set; }

    /// <summary>
    /// Gets the second factor method used.
    /// </summary>
    public string? MfaMethod { get; private set; }

    /// <summary>
    /// Gets the reason of a failure.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the user agent.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets the hash of the previous entry of the chain.
    /// </summary>
    public string PreviousHash { get; private set; } = GenesisHash;

    /// <summary>
    /// Gets the hash of this entry.
    /// </summary>
    public string CurrentHash { get; private set; } = GenesisHash;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the subject, actor and client of the event.
    /// </summary>
    /// <param name="subjectUserId">The user the event is about.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <param name="authMethod">The authentication method.</param>
    /// <param name="mfaMethod">The second factor method.</param>
    /// <param name="reason">The failure reason.</param>
    /// <param name="ipAddress">The client address.</param>
    /// <param name="userAgent">The user agent.</param>
    public void Describe(Guid? subjectUserId, Guid? actorUserId, string? authMethod, string? mfaMethod, string? reason, string? ipAddress, string? userAgent)
    {
        SubjectUserId = subjectUserId;
        ActorUserId = actorUserId;
        AuthMethod = Normalize(authMethod);
        MfaMethod = Normalize(mfaMethod);
        Reason = Normalize(reason);
        IpAddress = Normalize(ipAddress);
        UserAgent = Normalize(userAgent);
    }

    /// <summary>
    /// Appends the entry to a chain: sets the position and the hashes.
    /// </summary>
    /// <param name="sequence">The position (the previous position plus one).</param>
    /// <param name="previousHash">The hash of the previous entry, <see cref="GenesisHash"/> for the first one.</param>
    public void Chain(long sequence, string previousHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(previousHash);
        Sequence = sequence;
        PreviousHash = previousHash;
        CurrentHash = ComputeHash();
    }

    /// <summary>
    /// Verifies that the stored hash matches the content of the entry.
    /// </summary>
    /// <returns><see langword="true"/> when untouched.</returns>
    public bool VerifyHash() => string.Equals(CurrentHash, ComputeHash(), StringComparison.Ordinal);

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private string ComputeHash()
    {
        var payload = string.Join(
            '|',
            PreviousHash,
            Sequence.ToString(CultureInfo.InvariantCulture),
            Id.ToString("N"),
            TenantId?.ToString("N") ?? string.Empty,
            EventType,
            Status,
            OccurredAt.ToString("O", CultureInfo.InvariantCulture),
            SubjectUserId?.ToString("N") ?? string.Empty,
            ActorUserId?.ToString("N") ?? string.Empty,
            AuthMethod ?? string.Empty,
            MfaMethod ?? string.Empty,
            Reason ?? string.Empty);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
    }
}
