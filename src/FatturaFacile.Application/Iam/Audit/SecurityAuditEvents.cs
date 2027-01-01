// <copyright file="SecurityAuditEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Audit;

/// <summary>
/// The catalogue of security audit event types.
/// </summary>
public static class SecurityAuditEvents
{
    /// <summary>
    /// A password reset was requested.
    /// </summary>
    public const string PasswordResetRequested = "auth.password_reset.requested";

    /// <summary>
    /// A password was reset with a token.
    /// </summary>
    public const string PasswordReset = "auth.password_reset.completed";

    /// <summary>
    /// A password was changed by its owner.
    /// </summary>
    public const string PasswordChanged = "auth.password.changed";

    /// <summary>
    /// An e-mail address was verified.
    /// </summary>
    public const string EmailVerified = "auth.email.verified";

    /// <summary>
    /// A second factor was enabled.
    /// </summary>
    public const string TwoFactorEnabled = "auth.two_factor.enabled";

    /// <summary>
    /// A second factor was disabled.
    /// </summary>
    public const string TwoFactorDisabled = "auth.two_factor.disabled";

    /// <summary>
    /// The recovery codes were regenerated.
    /// </summary>
    public const string RecoveryCodesRegenerated = "auth.two_factor.recovery_codes_regenerated";

    /// <summary>
    /// The second factor of a member was reset by an administrator.
    /// </summary>
    public const string TwoFactorMemberReset = "auth.two_factor.member_reset";

    /// <summary>
    /// The two factor policy of the tenant changed.
    /// </summary>
    public const string TwoFactorPolicyUpdated = "security.two_factor_policy.updated";

    /// <summary>
    /// One trusted device was revoked.
    /// </summary>
    public const string TrustedDeviceRevoked = "auth.trusted_device.revoked";

    /// <summary>
    /// Every trusted device was revoked.
    /// </summary>
    public const string TrustedDevicesRevoked = "auth.trusted_devices.revoked";

    /// <summary>
    /// A session was revoked.
    /// </summary>
    public const string SessionRevoked = "auth.session.revoked";

    /// <summary>
    /// The other sessions of a user were revoked.
    /// </summary>
    public const string SessionsRevoked = "auth.sessions.revoked_others";

    /// <summary>
    /// The security policy of the tenant changed.
    /// </summary>
    public const string PolicyUpdated = "security.policy.updated";

    /// <summary>
    /// An invitation was accepted.
    /// </summary>
    public const string InvitationAccepted = "auth.invitation.accepted";

    /// <summary>
    /// A masked personal data field was disclosed.
    /// </summary>
    public const string PiiUnmasked = "security.pii.unmasked";

    /// <summary>
    /// A tenant was created through the self-service registration.
    /// </summary>
    public const string TenantRegistered = "auth.tenant.registered";

    /// <summary>
    /// An access delegation was created.
    /// </summary>
    public const string DelegationCreated = "access.delegation.created";

    /// <summary>
    /// An access delegation was revoked.
    /// </summary>
    public const string DelegationRevoked = "access.delegation.revoked";

    /// <summary>
    /// The plan or the people limits of a tenant were changed by a platform administrator.
    /// </summary>
    public const string AccessPlanChanged = "access.plan.changed";

    /// <summary>
    /// A tenant access request was approved by a platform administrator.
    /// </summary>
    public const string AccessRequestApproved = "access.request.approved";

    /// <summary>
    /// A tenant access request was moved to an existing tenant by a platform administrator.
    /// </summary>
    public const string AccessRequestMoved = "access.request.moved";

    /// <summary>
    /// A tenant access request was rejected by a platform administrator.
    /// </summary>
    public const string AccessRequestRejected = "access.request.rejected";

    /// <summary>The OIDC provider of the tenant was configured.</summary>
    public const string SsoConfigured = "security.sso.configured";

    /// <summary>The OIDC provider of the tenant was removed.</summary>
    public const string SsoRemoved = "security.sso.removed";

    /// <summary>The SAML provider of the tenant was configured.</summary>
    public const string SamlConfigured = "security.saml.configured";

    /// <summary>The SAML provider of the tenant was removed.</summary>
    public const string SamlRemoved = "security.saml.removed";

    /// <summary>A user signed in through single sign-on.</summary>
    public const string SsoLogin = "auth.sso.login";

    /// <summary>A second factor challenge was answered correctly.</summary>
    public const string TwoFactorChallengePassed = "auth.two_factor.challenge_passed";

    /// <summary>A second factor challenge was answered wrongly.</summary>
    public const string TwoFactorChallengeFailed = "auth.two_factor.challenge_failed";

    /// <summary>A code-channel second factor was confirmed.</summary>
    public const string TwoFactorMethodEnabled = "auth.two_factor.method_enabled";

    /// <summary>A code-channel second factor was removed.</summary>
    public const string TwoFactorMethodDisabled = "auth.two_factor.method_disabled";

    /// <summary>
    /// A passkey was registered.
    /// </summary>
    public const string PasskeyRegistered = "auth.passkey.registered";

    /// <summary>
    /// A passkey was renamed.
    /// </summary>
    public const string PasskeyRenamed = "auth.passkey.renamed";

    /// <summary>
    /// A passkey was revoked.
    /// </summary>
    public const string PasskeyRevoked = "auth.passkey.revoked";

    /// <summary>
    /// A sign-in with a passkey succeeded or failed.
    /// </summary>
    public const string PasskeyLogin = "auth.passkey.login";

    /// <summary>
    /// The SCIM bearer token of the tenant was rotated.
    /// </summary>
    public const string ScimTokenRotated = "security.scim_token.rotated";

    /// <summary>
    /// The SCIM bearer token of the tenant was revoked.
    /// </summary>
    public const string ScimTokenRevoked = "security.scim_token.revoked";

    /// <summary>A custom role was created.</summary>
    public const string RoleCreated = "access.role.created";

    /// <summary>A custom role was changed.</summary>
    public const string RoleUpdated = "access.role.updated";

    /// <summary>A custom role was deleted.</summary>
    public const string RoleDeleted = "access.role.deleted";

    /// <summary>The attribute-based rules of a role were replaced.</summary>
    public const string RoleRulesUpdated = "access.role.abac_updated";

    /// <summary>The field policies of a role were replaced.</summary>
    public const string RoleFieldPoliciesUpdated = "access.role.field_policies_updated";

    /// <summary>The roles of a member were replaced.</summary>
    public const string RolesAssigned = "access.roles.assigned";

    /// <summary>An administrator ended the sessions of a member.</summary>
    public const string SessionsRevokedByAdministrator = "auth.sessions.revoked_by_admin";

    /// <summary>An owner started impersonating a member.</summary>
    public const string ImpersonationStarted = "access.impersonation_started";

    /// <summary>An owner stopped impersonating a member.</summary>
    public const string ImpersonationEnded = "access.impersonation_ended";

    /// <summary>A member was added.</summary>
    public const string MemberAdded = "access.member.added";

    /// <summary>A member was changed.</summary>
    public const string MemberUpdated = "access.member.updated";

    /// <summary>A member was removed.</summary>
    public const string MemberRemoved = "access.member.removed";

    /// <summary>A member was suspended.</summary>
    public const string MemberSuspended = "access.member.suspended";

    /// <summary>A member was reactivated.</summary>
    public const string MemberReactivated = "access.member.reactivated";

    /// <summary>An administrator unlocked a member.</summary>
    public const string MemberUnlocked = "auth.account.unlocked";

    /// <summary>An invitation was sent.</summary>
    public const string InvitationSent = "access.invitation.sent";

    /// <summary>An invitation was sent again.</summary>
    public const string InvitationResent = "access.invitation.resent";

    /// <summary>An invitation was revoked.</summary>
    public const string InvitationRevoked = "access.invitation.revoked";

    /// <summary>
    /// Gets every known event type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        PasswordResetRequested,
        PasswordReset,
        PasswordChanged,
        EmailVerified,
        TwoFactorEnabled,
        TwoFactorDisabled,
        RecoveryCodesRegenerated,
        TwoFactorMemberReset,
        TwoFactorPolicyUpdated,
        TrustedDeviceRevoked,
        TrustedDevicesRevoked,
        SessionRevoked,
        SessionsRevoked,
        PolicyUpdated,
        InvitationAccepted,
        DelegationCreated,
        DelegationRevoked,
        AccessPlanChanged,
        AccessRequestApproved,
        AccessRequestMoved,
        AccessRequestRejected,
        SsoConfigured,
        SsoRemoved,
        SamlConfigured,
        SamlRemoved,
        SsoLogin,
        TwoFactorChallengePassed,
        TwoFactorChallengeFailed,
        TwoFactorMethodEnabled,
        TwoFactorMethodDisabled,
        PasskeyRegistered,
        PasskeyRenamed,
        PasskeyRevoked,
        PasskeyLogin,
        ScimTokenRotated,
        ScimTokenRevoked,
        PiiUnmasked,
        TenantRegistered,
        RoleCreated,
        RoleUpdated,
        RoleDeleted,
        RoleRulesUpdated,
        RoleFieldPoliciesUpdated,
        RolesAssigned,
        SessionsRevokedByAdministrator,
        ImpersonationStarted,
        ImpersonationEnded,
        MemberAdded,
        MemberUpdated,
        MemberRemoved,
        MemberSuspended,
        MemberReactivated,
        MemberUnlocked,
        InvitationSent,
        InvitationResent,
        InvitationRevoked,
    ];

    /// <summary>
    /// Gets the category of an event type: the segment before the first dot.
    /// </summary>
    /// <param name="eventType">The event type.</param>
    /// <returns>The category.</returns>
    public static string CategoryOf(string eventType)
    {
        ArgumentNullException.ThrowIfNull(eventType);
        var dot = eventType.IndexOf('.', StringComparison.Ordinal);
        return dot > 0 ? eventType[..dot] : eventType;
    }
}
