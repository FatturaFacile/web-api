// <copyright file="AssociationCredentialService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Resolves, formats, and signs QR codes and RFID/NFC badges for association members.
/// </summary>
/// <param name="credentials">The credential repository.</param>
/// <param name="options">The association options.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class AssociationCredentialService(
    IRepository<AssociationCredential> credentials,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider)
{
    private const string Version = "AC1";

    private const string PublicIdAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>
    /// Computes the blind-index lookup hash for a physical badge UID within a tenant.
    /// </summary>
    /// <param name="badgeUid">The raw badge UID.</param>
    /// <param name="tenantId">The owning tenant identifier.</param>
    /// <returns>The lowercase SHA-256 hex digest.</returns>
    public static string BadgeHash(string badgeUid, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(badgeUid);
        var input = $"{tenantId:D}|{badgeUid.Trim()}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(input)));
    }

    /// <summary>
    /// Builds the signed QR payload text for a QR credential.
    /// </summary>
    /// <param name="credential">The QR credential.</param>
    /// <returns>The signed QR payload string.</returns>
    public string BuildQrPayload(AssociationCredential credential)
    {
        ArgumentNullException.ThrowIfNull(credential);
        var body = $"{Version}.{credential.PublicId}";
        return $"{body}.{ComputeSignature(body)}";
    }

    /// <summary>
    /// Gets the latest active (non-revoked) QR credential for a member.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current QR credential, or <see langword="null"/> if none exists.</returns>
    public async Task<AssociationCredential?> GetCurrentQrAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        var list = await credentials.ListAsync(
            c => c.MemberId == memberId && c.Kind == AssociationCredential.QrKind && c.RevokedAt == null,
            cancellationToken).ConfigureAwait(false);

        return list.OrderByDescending(c => c.CreatedAt).FirstOrDefault();
    }

    /// <summary>Issues a new QR for a person, revoking the current ones. The caller saves.</summary>
    /// <param name="memberId">The person.</param>
    /// <param name="expiresAt">When the QR stops working.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new credential.</returns>
    public async Task<AssociationCredential> IssueQrAsync(Guid memberId, DateTime? expiresAt, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var previous = await credentials.ListAsync(
            c => c.MemberId == memberId && c.Kind == AssociationCredential.QrKind && c.RevokedAt == null,
            cancellationToken).ConfigureAwait(false);
        foreach (var row in previous)
        {
            var tracked = await credentials.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                tracked.RevokedAt = now;
                tracked.RevokedReason = "replaced";
            }
        }

        var credential = new AssociationCredential
        {
            MemberId = memberId,
            Kind = AssociationCredential.QrKind,
            PublicId = RandomNumberGenerator.GetString(PublicIdAlphabet, 32),
            ExpiresAt = expiresAt,
        };
        await credentials.AddAsync(credential, cancellationToken).ConfigureAwait(false);
        return credential;
    }

    /// <summary>Revokes every credential of a person. The caller saves.</summary>
    /// <param name="memberId">The person.</param>
    /// <param name="reason">Why.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RevokeAllAsync(Guid memberId, string reason, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var live = await credentials.ListAsync(c => c.MemberId == memberId && c.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var row in live)
        {
            var tracked = await credentials.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is not null)
            {
                tracked.RevokedAt = now;
                tracked.RevokedReason = reason;
            }
        }
    }

    /// <summary>
    /// Resolves a presented QR payload or badge UID for the specified tenant.
    /// </summary>
    /// <param name="presented">The presented QR payload or badge UID.</param>
    /// <param name="tenantId">The tenant identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved credential (if found) and an optional denial reason code.</returns>
    public Task<(AssociationCredential? Credential, string? ReasonCode)> ResolveAsync(
        string presented,
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(presented);
        return ResolveCoreAsync(presented, tenantId, cancellationToken);
    }

    private static bool FixedTimeEquals(string expected, string actual)
    {
        var left = Encoding.UTF8.GetBytes(expected);
        var right = Encoding.UTF8.GetBytes(actual);
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }

    private async Task<(AssociationCredential? Credential, string? ReasonCode)> ResolveCoreAsync(
        string presented,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var parts = presented.Split('.');
        AssociationCredential? credential;

        if (parts.Length == 3 && string.Equals(parts[0], Version, StringComparison.Ordinal))
        {
            var expected = ComputeSignature($"{parts[0]}.{parts[1]}");
            if (!FixedTimeEquals(expected, parts[2]))
            {
                return (null, "invalid_signature");
            }

            var found = await credentials.ListAsync(
                c => c.PublicId == parts[1] && c.Kind == AssociationCredential.QrKind,
                cancellationToken).ConfigureAwait(false);
            credential = found.Count > 0 ? found[0] : null;
        }
        else
        {
            var hash = BadgeHash(presented, tenantId);
            var found = await credentials.ListAsync(c => c.LookupHash == hash, cancellationToken).ConfigureAwait(false);
            credential = found.Count > 0 ? found[0] : null;
        }

        if (credential is null)
        {
            return (null, "unknown_credential");
        }

        if (credential.RevokedAt is not null)
        {
            return (credential, "credential_revoked");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        return credential.ExpiresAt is not null && credential.ExpiresAt <= now
            ? (credential, "credential_expired")
            : (credential, null);
    }

    private string ComputeSignature(string body)
    {
        var key = Encoding.UTF8.GetBytes(options.Value.CredentialSecret);
        var payload = Encoding.UTF8.GetBytes(body);
        var hash = HMACSHA256.HashData(key, payload);
        return Convert.ToHexStringLower(hash)[..32];
    }
}
