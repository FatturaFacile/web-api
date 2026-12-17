// <copyright file="ConsentLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// An entry of the tamper-evident consent ledger (GDPR art. 7(1); table "privacy_consent_ledger"). The ledger is append
/// only: an entry has no way to change, and every entry carries the hash of the previous one of the tenant.
/// </summary>
public sealed class ConsentLedgerEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The "previous hash" of the first entry of a tenant.
    /// </summary>
    public const string GenesisHash = "0000000000000000000000000000000000000000000000000000000000000000";

    /// <summary>
    /// The maximum length of the user agent that is kept.
    /// </summary>
    public const int UserAgentMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConsentLedgerEntry"/> class and computes its hash.
    /// </summary>
    /// <param name="sequence">The position in the ledger of the tenant, starting at 1.</param>
    /// <param name="subjectType">The kind of data subject, a <see cref="DsarSubjectTypes"/> value.</param>
    /// <param name="subjectEntityId">The identifier of the record of the data subject, when linked.</param>
    /// <param name="subjectIdentifierHash">The keyed hash of the identifier (e-mail) of the data subject.</param>
    /// <param name="purposeCode">The purpose the consent is for.</param>
    /// <param name="consentGranted">Whether the consent is granted or withdrawn.</param>
    /// <param name="policyVersion">The privacy policy version.</param>
    /// <param name="capturedAt">The instant the consent was captured (UTC, kept to the second).</param>
    /// <param name="ipAddress">The IP address of the capture.</param>
    /// <param name="userAgent">The user agent of the capture (cut at <see cref="UserAgentMaxLength"/>).</param>
    /// <param name="proofChannel">The capture channel, a <see cref="ConsentProofChannels"/> value.</param>
    /// <param name="previousEntryHash">The hash of the previous entry, or <see cref="GenesisHash"/>.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of an immutable ledger entry, bound by name by the persistence mapping.")]
    public ConsentLedgerEntry(
        int sequence,
        string subjectType,
        string? subjectEntityId,
        string subjectIdentifierHash,
        string purposeCode,
        bool consentGranted,
        string policyVersion,
        DateTime capturedAt,
        string? ipAddress,
        string? userAgent,
        string proofChannel,
        string previousEntryHash)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1);
        ArgumentException.ThrowIfNullOrWhiteSpace(subjectIdentifierHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(purposeCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(policyVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(previousEntryHash);
        if (!DsarSubjectTypes.IsValid(subjectType))
        {
            throw new ArgumentException("Unknown subject type '" + subjectType + "'.", nameof(subjectType));
        }

        if (!ConsentProofChannels.IsValid(proofChannel))
        {
            throw new ArgumentException("Unknown proof channel '" + proofChannel + "'.", nameof(proofChannel));
        }

        Sequence = sequence;
        SubjectType = subjectType;
        SubjectEntityId = string.IsNullOrWhiteSpace(subjectEntityId) ? null : subjectEntityId.Trim();
        SubjectIdentifierHash = subjectIdentifierHash;
        PurposeCode = purposeCode;
        ConsentGranted = consentGranted;
        PolicyVersion = policyVersion;
        CapturedAt = TruncateToSecond(capturedAt);
        IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress;
        UserAgent = string.IsNullOrEmpty(userAgent) ? null : userAgent[..Math.Min(userAgent.Length, UserAgentMaxLength)];
        ProofChannel = proofChannel;
        PreviousEntryHash = previousEntryHash;
        EntryHash = ComputeHash(this, previousEntryHash);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the position in the ledger of the tenant.
    /// </summary>
    public int Sequence { get; }

    /// <summary>
    /// Gets the kind of data subject, a <see cref="DsarSubjectTypes"/> value.
    /// </summary>
    public string SubjectType { get; }

    /// <summary>
    /// Gets the identifier of the record of the data subject, when linked.
    /// </summary>
    public string? SubjectEntityId { get; }

    /// <summary>
    /// Gets the keyed hash of the identifier of the data subject.
    /// </summary>
    public string SubjectIdentifierHash { get; }

    /// <summary>
    /// Gets the purpose the consent is for.
    /// </summary>
    public string PurposeCode { get; }

    /// <summary>
    /// Gets a value indicating whether the consent is granted (otherwise withdrawn).
    /// </summary>
    public bool ConsentGranted { get; }

    /// <summary>
    /// Gets the privacy policy version.
    /// </summary>
    public string PolicyVersion { get; }

    /// <summary>
    /// Gets the instant the consent was captured.
    /// </summary>
    public DateTime CapturedAt { get; }

    /// <summary>
    /// Gets the IP address of the capture.
    /// </summary>
    public string? IpAddress { get; }

    /// <summary>
    /// Gets the user agent of the capture.
    /// </summary>
    public string? UserAgent { get; }

    /// <summary>
    /// Gets the capture channel, a <see cref="ConsentProofChannels"/> value.
    /// </summary>
    public string ProofChannel { get; }

    /// <summary>
    /// Gets the hash of the previous entry of the tenant.
    /// </summary>
    public string PreviousEntryHash { get; }

    /// <summary>
    /// Gets the hash of this entry.
    /// </summary>
    public string EntryHash { get; }

    /// <summary>
    /// Computes the hash of an entry chained to a previous hash: SHA-256 over the previous hash and the canonical JSON of
    /// the content fields sorted by name.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <param name="previousHash">The previous hash.</param>
    /// <returns>The lower-case hexadecimal hash.</returns>
    public static string ComputeHash(ConsentLedgerEntry entry, string previousHash)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(previousHash);
        var content = new SortedDictionary<string, string?>(StringComparer.Ordinal)
        {
            ["captured_at"] = entry.CapturedAt.ToString("O", CultureInfo.InvariantCulture),
            ["consent_granted"] = entry.ConsentGranted ? "true" : "false",
            ["ip_address"] = entry.IpAddress,
            ["policy_version"] = entry.PolicyVersion,
            ["proof_channel"] = entry.ProofChannel,
            ["purpose_code"] = entry.PurposeCode,
            ["sequence"] = entry.Sequence.ToString(CultureInfo.InvariantCulture),
            ["subject_entity_id"] = entry.SubjectEntityId,
            ["subject_identifier_hash"] = entry.SubjectIdentifierHash,
            ["subject_type"] = entry.SubjectType,
            ["user_agent"] = entry.UserAgent,
        };
        var bytes = Encoding.UTF8.GetBytes(previousHash + "|" + JsonSerializer.Serialize(content));
        return Convert.ToHexStringLower(SHA256.HashData(bytes));
    }

    /// <summary>
    /// Finds the first entry of a ledger whose link or hash does not match.
    /// </summary>
    /// <param name="entries">The entries of one tenant, in sequence order.</param>
    /// <returns>The sequence of the first broken entry, or <see langword="null"/> when the chain is intact.</returns>
    public static int? FirstBrokenSequence(IEnumerable<ConsentLedgerEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var previous = GenesisHash;
        foreach (var entry in entries)
        {
            if (!string.Equals(entry.PreviousEntryHash, previous, StringComparison.Ordinal)
                || !string.Equals(entry.EntryHash, ComputeHash(entry, previous), StringComparison.Ordinal))
            {
                return entry.Sequence;
            }

            previous = entry.EntryHash;
        }

        return null;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    private static DateTime TruncateToSecond(DateTime value)
    {
        var utc = value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
        return new DateTime(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc);
    }
}
