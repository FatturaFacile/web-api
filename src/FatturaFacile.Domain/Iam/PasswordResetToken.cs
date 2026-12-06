// <copyright file="PasswordResetToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A single-use password reset token (table "password_reset_tokens"). Only the SHA-256 hash of the token is stored.
/// </summary>
public sealed class PasswordResetToken : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PasswordResetToken"/> class.
    /// </summary>
    /// <param name="userId">The account the token belongs to.</param>
    /// <param name="tokenHash">The hash of the opaque token.</param>
    /// <param name="expiresAt">The expiry instant (UTC).</param>
    public PasswordResetToken(Guid userId, string tokenHash, DateTime expiresAt)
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
    /// Gets the client address that requested the reset.
    /// </summary>
    public string? CreatedIp { get; private set; }

    /// <summary>
    /// Gets the user agent that requested the reset.
    /// </summary>
    public string? CreatedUserAgent { get; private set; }

    /// <summary>
    /// Records the client that requested the reset.
    /// </summary>
    /// <param name="ipAddress">The client address.</param>
    /// <param name="userAgent">The user agent.</param>
    public void RecordOrigin(string? ipAddress, string? userAgent)
    {
        CreatedIp = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
        CreatedUserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim();
    }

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
