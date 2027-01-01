// <copyright file="IamRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Delegations;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Application.Iam.Verification;
using FatturaFacile.Application.Settings.Invitations;
using FatturaFacile.Application.Settings.Members;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Iam;

/// <summary>
/// Service registration of the authentication and security module.
/// </summary>
public static class IamRegistration
{
    /// <summary>
    /// Registers the services shared by the handlers of the module.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddIam(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ISecurityPolicyProvider, SecurityPolicyProvider>();
        _ = services.AddScoped<ISecurityAuditWriter, SecurityAuditWriter>();
        _ = services.AddScoped<IUserSessionRegistry, UserSessionRegistry>();
        _ = services.AddScoped<PasswordResetTokenGuard>();
        _ = services.AddScoped<PasswordAcceptanceGuard>();
        _ = services.AddScoped<PasswordConfirmationGuard>();
        _ = services.AddScoped<EmailVerificationIssuer>();
        _ = services.AddScoped<TwoFactorRequirement>();
        _ = services.AddScoped<TwoFactorStatusReader>();
        _ = services.AddScoped<MfaMemberReader>();
        _ = services.AddScoped<DelegationAssembler>();
        _ = services.AddScoped<SsoSignInProcessor>();
        _ = services.AddScoped<InvitationLookup>();
        _ = services.AddScoped<MemberAdministration>();
        _ = services.AddScoped<TenantInvitationDesk>();
        _ = services.AddScim();
        _ = services.AddScoped<ChallengeResolver>();
        _ = services.AddScoped<FactorCodeDispatcher>();
        _ = services.AddScoped<IFactorVerifier, TotpFactorVerifier>();
        _ = services.AddScoped<IFactorVerifier, RecoveryCodeFactorVerifier>();
        _ = services.AddScoped<IFactorVerifier, EmailFactorVerifier>();
        _ = services.AddScoped<IFactorVerifier, SmsFactorVerifier>();
        _ = services.AddScoped<IFactorVerifier, PushFactorVerifier>();
        return services;
    }
}
