// <copyright file="WebAuthnCredential.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A WebAuthn credential (passkey) registered by a user. The credential belongs to the user, not to a tenant, so it
/// works across every tenant the user is a member of.
/// </summary>
public sealed class WebAuthnCredential : BaseEnterpriseEntity
{
    /// <summary>
    /// The maximum length of a passkey name.
    /// </summary>
    public const int NameMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="WebAuthnCredential"/> class.
    /// </summary>
    /// <param name="userId">The owner.</param>
    /// <param name="credentialId">The credential identifier (Base64Url).</param>
    /// <param name="publicKey">The credential public key (Base64).</param>
    /// <param name="name">The user chosen name.</param>
    public WebAuthnCredential(Guid userId, string credentialId, string publicKey, string name)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(credentialId);
        ArgumentException.ThrowIfNullOrWhiteSpace(publicKey);
        UserId = userId;
        CredentialId = credentialId;
        PublicKey = publicKey;
        Name = Normalize(name);
    }

    /// <summary>
    /// Gets the owner.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the credential identifier (Base64Url).
    /// </summary>
    public string CredentialId { get; }

    /// <summary>
    /// Gets the credential public key (Base64).
    /// </summary>
    public string PublicKey { get; }

    /// <summary>
    /// Gets the user chosen name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the signature counter reported by the authenticator.
    /// </summary>
    public long SignCount { get; private set; }

    /// <summary>
    /// Gets the authenticator model identifier, when known.
    /// </summary>
    public string? Aaguid { get; private set; }

    /// <summary>
    /// Gets the last time the passkey signed somebody in.
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// Gets the revocation time; <see langword="null"/> while the passkey is active.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the passkey is revoked.
    /// </summary>
    public bool IsRevoked => RevokedAt is not null;

    /// <summary>
    /// Records the authenticator metadata at registration.
    /// </summary>
    /// <param name="signCount">The initial signature counter.</param>
    /// <param name="aaguid">The authenticator model identifier.</param>
    public void Describe(long signCount, string? aaguid)
    {
        SignCount = signCount;
        Aaguid = string.IsNullOrWhiteSpace(aaguid) ? null : aaguid.Trim();
    }

    /// <summary>
    /// Renames the passkey.
    /// </summary>
    /// <param name="name">The new name.</param>
    public void Rename(string name) => Name = Normalize(name);

    /// <summary>
    /// Records a successful assertion.
    /// </summary>
    /// <param name="now">The current time.</param>
    /// <param name="signCount">The new signature counter.</param>
    public void RecordUse(DateTime now, long signCount)
    {
        LastUsedAt = now;
        SignCount = signCount;
    }

    /// <summary>
    /// Revokes the passkey (idempotent).
    /// </summary>
    /// <param name="now">The current time.</param>
    public void Revoke(DateTime now) => RevokedAt ??= now;

    private static string Normalize(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmed = name.Trim();
        return trimmed.Length > NameMaxLength ? trimmed[..NameMaxLength] : trimmed;
    }
}
