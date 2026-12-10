// <copyright file="MobileDeviceSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// A device of a user that signed in to the native mobile app (table "mobile_device_sessions"). A revoked device (lost phone,
/// employee offboarding) is refused on every route and asked to wipe its offline cache.
/// </summary>
public sealed class MobileDeviceSession : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest device identifier and device name.</summary>
    public const int DeviceTextMaxLength = 191;

    /// <summary>The longest app version.</summary>
    public const int AppVersionMaxLength = 30;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the owner of the device.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the identifier the app generated for the installation.</summary>
    public string DeviceId { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the device.</summary>
    public string? DeviceName { get; set; }

    /// <summary>Gets or sets the platform, one of <see cref="MobilePlatforms"/>.</summary>
    public string Platform { get; set; } = MobilePlatforms.Android;

    /// <summary>Gets or sets the push provider, one of <see cref="PushProviders"/>.</summary>
    public string? PushProvider { get; set; }

    /// <summary>Gets or sets the push token; it is never shown by the API.</summary>
    public string? PushToken { get; set; }

    /// <summary>Gets or sets the version of the app.</summary>
    public string? AppVersion { get; set; }

    /// <summary>Gets or sets a value indicating whether the biometric unlock is enrolled on the device.</summary>
    public bool BiometricEnrolled { get; set; }

    /// <summary>Gets or sets a value indicating whether the user receives the approval requests as push actions.</summary>
    public bool PushApprovalEnabled { get; set; }

    /// <summary>
    /// Gets or sets the server-side session of the access token the device signed in with (Laravel "access_token_id"): the bearer
    /// tokens of this API are stateless, so the binding is the session identifier they carry.
    /// </summary>
    public Guid? UserSessionId { get; set; }

    /// <summary>Gets or sets when the device was last seen.</summary>
    public DateTime? LastActiveAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the device was revoked.</summary>
    public bool IsRevoked { get; set; }

    /// <summary>Gets or sets when the device was revoked.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets why the device was revoked: "lost_or_stolen" or "admin_revoked".</summary>
    public string? RevokeReason { get; set; }

    /// <summary>Gets or sets when the wipe of the offline cache was requested.</summary>
    public DateTime? WipeRequestedAt { get; set; }

    /// <summary>Gets or sets when the device confirmed the wipe.</summary>
    public DateTime? WipeAcknowledgedAt { get; set; }

    /// <summary>Gets a value indicating whether the device was revoked and did not yet confirm the wipe of its cache.</summary>
    public bool NeedsWipe => IsRevoked && WipeRequestedAt is not null && WipeAcknowledgedAt is null;

    /// <summary>Lifts a previous revocation: a fresh authenticated registration reactivates the device.</summary>
    public void Reactivate()
    {
        IsRevoked = false;
        RevokedAt = null;
        RevokeReason = null;
        WipeRequestedAt = null;
        WipeAcknowledgedAt = null;
    }

    /// <summary>Cuts the access of the device and requests the wipe of its offline cache.</summary>
    /// <param name="at">When.</param>
    /// <param name="reason">Why.</param>
    public void Revoke(DateTime at, string reason)
    {
        IsRevoked = true;
        RevokedAt = at;
        RevokeReason = reason;
        WipeRequestedAt = at;
        WipeAcknowledgedAt = null;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
