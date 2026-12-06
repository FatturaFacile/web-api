// <copyright file="EmailVerificationToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A single-use e-mail verification token (table "email_verification_tokens"). Only the SHA-256 hash is stored.
/// </summary>
public sealed class EmailVerificationToken : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailVerificationToken"/> class.
    /// </summary>
    /// <param name="userId">The account the token belongs to.</param>
    /// <param name="tokenHash">The hash of the opaque token.</param>
    /// <param name="expiresAt">The expiry instant (UTC).</param>
    public EmailVerificationToken(Guid userId, string tokenHash, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Gets the account the token belongs to.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the SHA-256 hash (hex) of the opaque token.
    /// </summary>
    public string TokenHash { get; }

    /// <summary>
    /// Gets the expiry instant (UTC).
    /// </summary>
    public DateTime ExpiresAt { get; }

    /// <summary>
    /// Gets the instant the token was redeemed, if it was.
    /// </summary>
    public DateTime? UsedAt { get; private set; }

    /// <summary>
    /// Determines whether the token has been redeemed.
    /// </summary>
    /// <returns><see langword="true"/> when used.</returns>
    public bool IsUsed() => UsedAt is not null;

    /// <summary>
    /// Determines whether the token is expired at an instant.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns><see langword="true"/> when expired.</returns>
    public bool IsExpired(DateTime now) => ExpiresAt <= now;

    /// <summary>
    /// Marks the token as redeemed.
    /// </summary>
    /// <param name="now">The redemption instant (UTC).</param>
    public void MarkUsed(DateTime now) => UsedAt = now;
}
