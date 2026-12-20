// <copyright file="PortalAccessToken.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// A magic link of the customer portal (table "portal_access_tokens", Laravel "PortalAccessToken"): only the SHA-256 of the secret
/// token is stored. A link opens the portal of one contact of one company, for the whole dashboard or for one record.
/// </summary>
public sealed class PortalAccessToken : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The type of the links that open the dashboard of the customer portal.</summary>
    public const string DashboardType = "dashboard";

    /// <summary>Single-use, 15-minute magic link exchanged for a portal session.</summary>
    public const string LoginTokenType = "portal_login";

    /// <summary>Bearer session of the self-service customer portal.</summary>
    public const string SessionTokenType = "portal_session";

    /// <summary>
    /// The types of the links of other areas, which never open the customer portal.
    /// </summary>
    public static readonly IReadOnlyList<string> DedicatedTypes =
    [
        "association_area", "childcare_family", "supplier_portal", "supplier_portal_link", "portal_login", "portal_session",
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalAccessToken"/> class.
    /// </summary>
    /// <param name="contactId">The contact the link opens the portal of.</param>
    /// <param name="tokenHash">The SHA-256 of the secret token, as lowercase hexadecimal.</param>
    /// <param name="tokenType">The type of the link.</param>
    /// <param name="expiresAt">When the link expires.</param>
    /// <param name="isSingleUse">Whether the link works once.</param>
    public PortalAccessToken(Guid contactId, string tokenHash, string tokenType, DateTime expiresAt, bool isSingleUse)
    {
        ArgumentNullException.ThrowIfNull(tokenHash);
        ArgumentNullException.ThrowIfNull(tokenType);
        ContactId = contactId;
        TokenHash = tokenHash;
        TokenType = tokenType;
        ExpiresAt = expiresAt;
        IsSingleUse = isSingleUse;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalAccessToken"/> class for the persistence layer.</summary>
    private PortalAccessToken()
    {
        TokenHash = string.Empty;
        TokenType = DashboardType;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the contact.</summary>
    public Guid ContactId { get; }

    /// <summary>Gets the SHA-256 of the secret token.</summary>
    public string TokenHash { get; }

    /// <summary>Gets the type of the link.</summary>
    public string TokenType { get; }

    /// <summary>Gets the type of the record the link is limited to, or <see langword="null"/> for the whole portal.</summary>
    public string? ScopeType { get; private set; }

    /// <summary>Gets the record the link is limited to.</summary>
    public Guid? ScopeId { get; private set; }

    /// <summary>Gets when the link expires.</summary>
    public DateTime ExpiresAt { get; }

    /// <summary>Gets when the link was last opened.</summary>
    public DateTime? LastAccessedAt { get; private set; }

    /// <summary>Gets a value indicating whether the link works once.</summary>
    public bool IsSingleUse { get; }

    /// <summary>Gets when a single-use link was used.</summary>
    public DateTime? UsedAt { get; private set; }

    /// <summary>Gets when the link was revoked.</summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>Gets the HMAC-SHA256 hash of the pending one-time password, if any.</summary>
    public string? OtpHash { get; private set; }

    /// <summary>Gets when the pending one-time password expires, if any.</summary>
    public DateTime? OtpExpiresAt { get; private set; }

    /// <summary>Gets the number of failed one-time password attempts.</summary>
    public int OtpAttempts { get; private set; }

    /// <summary>Gets a value indicating whether the link opens the customer portal and not an area of its own.</summary>
    public bool OpensCustomerPortal => !DedicatedTypes.Contains(TokenType, StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Limits the link to one record.</summary>
    /// <param name="scopeType">The type of the record.</param>
    /// <param name="scopeId">The record.</param>
    public void LimitTo(string scopeType, Guid scopeId)
    {
        ScopeType = scopeType;
        ScopeId = scopeId;
    }

    /// <summary>Gets whether the link can still be used: not revoked, not expired and not already used when it is single-use.</summary>
    /// <param name="now">The moment.</param>
    /// <returns><see langword="true"/> when the link works.</returns>
    public bool IsValid(DateTime now) => RevokedAt is null && ExpiresAt > now && (!IsSingleUse || UsedAt is null);

    /// <summary>Records that the link was opened.</summary>
    /// <param name="now">The moment.</param>
    public void Touch(DateTime now) => LastAccessedAt = now;

    /// <summary>Records that a single-use link was used.</summary>
    /// <param name="now">The moment.</param>
    public void MarkUsed(DateTime now) => UsedAt = now;

    /// <summary>Revokes the link.</summary>
    /// <param name="now">The moment.</param>
    public void Revoke(DateTime now) => RevokedAt = now;

    /// <summary>Stores a pending one-time password hash and expiration.</summary>
    /// <param name="otpHash">The HMAC-SHA256 hash of the one-time password.</param>
    /// <param name="expiresAt">When the one-time password expires.</param>
    public void SetOtp(string otpHash, DateTime expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(otpHash);
        OtpHash = otpHash;
        OtpExpiresAt = expiresAt;
        OtpAttempts = 0;
    }

    /// <summary>Clears any pending one-time password state.</summary>
    public void ClearOtp()
    {
        OtpHash = null;
        OtpExpiresAt = null;
        OtpAttempts = 0;
    }

    /// <summary>Increments the failed one-time password attempt counter.</summary>
    public void IncrementOtpAttempts() => OtpAttempts++;
}
