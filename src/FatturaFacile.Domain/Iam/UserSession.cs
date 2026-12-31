// <copyright file="UserSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// An authenticated session of an account (table "user_sessions"): the server-side record behind a cookie or bearer
/// token, so that sessions can be listed, revoked and bounded by the tenant security policy.
/// </summary>
public sealed class UserSession : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserSession"/> class.
    /// </summary>
    /// <param name="userId">The account.</param>
    /// <param name="kind">One of <see cref="SessionKinds"/>.</param>
    /// <param name="startedAt">The start instant (UTC).</param>
    public UserSession(Guid userId, string kind, DateTime startedAt)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        if (!SessionKinds.IsValid(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown session kind.");
        }

        UserId = userId;
        Kind = kind;
        StartedAt = startedAt;
        LastActivityAt = startedAt;
    }

    /// <summary>
    /// Gets the account.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the kind, one of <see cref="SessionKinds"/>.
    /// </summary>
    public string Kind { get; }

    /// <summary>
    /// Gets the start instant (UTC).
    /// </summary>
    public DateTime StartedAt { get; }

    /// <summary>
    /// Gets the tenant whose security policy governs the session (the tenant the user was working in).
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the authentication method ("password", "sso", ...).
    /// </summary>
    public string AuthMethod { get; private set; } = "password";

    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the user agent.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets the instant of the last authenticated request.
    /// </summary>
    public DateTime LastActivityAt { get; private set; }

    /// <summary>
    /// Gets the instant the session was revoked, if it was.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Gets the account that revoked the session.
    /// </summary>
    public Guid? RevokedByUserId { get; private set; }

    /// <summary>
    /// Gets why the session was revoked.
    /// </summary>
    public string? RevocationReason { get; private set; }

    /// <summary>
    /// Gets the kind of client ("Web", "WpfDesktop", "FlutterMobile" or "PublicApi").
    /// </summary>
    public string ClientPlatform { get; private set; } = "PublicApi";

    /// <summary>
    /// Gets the ISO country of the client address.
    /// </summary>
    public string? GeoCountryCode { get; private set; }

    /// <summary>
    /// Gets the city of the client address.
    /// </summary>
    public string? GeoCity { get; private set; }

    /// <summary>
    /// Gets the device fingerprint.
    /// </summary>
    public string? DeviceFingerprint { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the session was revoked.
    /// </summary>
    public bool IsRevoked => RevokedAt is not null;

    /// <summary>
    /// Describes the client of the session.
    /// </summary>
    /// <param name="authMethod">The authentication method.</param>
    /// <param name="ipAddress">The client address.</param>
    /// <param name="userAgent">The user agent.</param>
    public void Describe(string authMethod, string? ipAddress, string? userAgent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authMethod);
        AuthMethod = authMethod.Trim();
        IpAddress = string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress.Trim();
        UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent.Trim();
    }

    /// <summary>
    /// Binds the session to the tenant whose policy governs it.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AttachTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records an authenticated request.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Touch(DateTime now) => LastActivityAt = now;

    /// <summary>
    /// Revokes the session; revoking twice keeps the first instant.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    public void Revoke(DateTime now) => RevokedAt ??= now;

    /// <summary>
    /// Revokes the session, recording who did it and why; an already revoked session is left unchanged.
    /// </summary>
    /// <param name="now">The instant (UTC).</param>
    /// <param name="by">The account that revokes, if a person did.</param>
    /// <param name="reason">The reason.</param>
    public void Revoke(DateTime now, Guid? by, string reason)
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAt = now;
        RevokedByUserId = by;
        RevocationReason = reason;
    }

    /// <summary>
    /// Records where the session comes from.
    /// </summary>
    /// <param name="platform">The kind of client.</param>
    /// <param name="countryCode">The ISO country.</param>
    /// <param name="city">The city.</param>
    /// <param name="deviceFingerprint">The device fingerprint.</param>
    public void DescribeOrigin(string platform, string? countryCode, string? city, string? deviceFingerprint)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(platform);
        ClientPlatform = platform;
        GeoCountryCode = countryCode;
        GeoCity = city;
        DeviceFingerprint = deviceFingerprint;
    }
}
