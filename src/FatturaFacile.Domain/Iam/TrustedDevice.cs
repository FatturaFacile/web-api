// <copyright file="TrustedDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// A browser or device that skips the second factor until it expires (table "trusted_devices"). Only the hash of the
/// device token is stored.
/// </summary>
public sealed class TrustedDevice : BaseEnterpriseEntity
{
    /// <summary>
    /// The maximum length of a device label.
    /// </summary>
    public const int LabelMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrustedDevice"/> class.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="tokenHash">The hash of the device token.</param>
    /// <param name="expiresAt">The expiry instant (UTC).</param>
    public TrustedDevice(Guid userId, string tokenHash, DateTime expiresAt)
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
    /// Gets the account.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the hash of the device token.
    /// </summary>
    public string TokenHash { get; }

    /// <summary>
    /// Gets the display label chosen by the user.
    /// </summary>
    public string? Label { get; private set; }

    /// <summary>
    /// Gets the address the device was trusted from.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the instant the device was last used.
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// Gets the expiry instant (UTC).
    /// </summary>
    public DateTime ExpiresAt { get; }

    /// <summary>
    /// Describes the device.
    /// </summary>
    /// <param name="label">The label (truncated to <see cref="LabelMaxLength"/>).</param>
    /// <param name="ipAddress">The client address.</param>
    public void Describe(string? label, string? ipAddress)
    {
        var trimmed = string.IsNullOrWhiteSpace(label) ? null : label.Trim();
        Label = trimmed is { Length: > LabelMaxLength } ? trimmed[..LabelMaxLength] : trimmed;
        IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
    }

    /// <summary>
    /// Records a use of the device.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Touch(DateTime now) => LastUsedAt = now;

    /// <summary>
    /// Determines whether the device is still trusted.
    /// </summary>
    /// <param name="now">The reference instant (UTC).</param>
    /// <returns><see langword="true"/> when not expired.</returns>
    public bool IsValid(DateTime now) => ExpiresAt > now;
}
