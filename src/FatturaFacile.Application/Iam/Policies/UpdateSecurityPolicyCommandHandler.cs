// <copyright file="UpdateSecurityPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="UpdateSecurityPolicyCommand"/>. A change that would lock the acting administrator out is refused:
/// requiring a second factor the administrator has not enrolled, restricting sign-in to ranges that exclude the current
/// address, or forcing single sign-on without an enabled provider.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="ssoProviders">The OpenID Connect provider repository.</param>
/// <param name="samlProviders">The SAML provider repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="client">The client of the request.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSecurityPolicyCommandHandler(
    IRepository<TenantSecurityPolicy> policies,
    IRepository<TenantMembership> memberships,
    IRepository<SsoProvider> ssoProviders,
    IRepository<SamlProvider> samlProviders,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    ITwoFactorGateway twoFactor,
    IClientInfo client,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateSecurityPolicyCommand, SecurityPolicyDto>
{
    /// <inheritdoc/>
    public Task<SecurityPolicyDto> Handle(UpdateSecurityPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SecurityPolicyValues Merge(SecurityPolicyValues current, UpdateSecurityPolicyCommand c) => current with
    {
        PasswordMinLength = c.PasswordMinLength.HasValue ? c.PasswordMinLength.Value ?? current.PasswordMinLength : current.PasswordMinLength,
        PasswordRequireMixedCase = c.PasswordRequireMixedCase.Value ?? current.PasswordRequireMixedCase,
        PasswordRequireNumbers = c.PasswordRequireNumbers.Value ?? current.PasswordRequireNumbers,
        PasswordRequireSymbols = c.PasswordRequireSymbols.Value ?? current.PasswordRequireSymbols,
        PasswordHistoryCount = c.PasswordHistoryCount.Value ?? current.PasswordHistoryCount,
        PasswordMaxAgeDays = c.PasswordMaxAgeDays.HasValue ? c.PasswordMaxAgeDays.Value : current.PasswordMaxAgeDays,
        PasswordCheckBreached = c.PasswordCheckBreached.Value ?? current.PasswordCheckBreached,
        LockoutMaxAttempts = c.LockoutMaxAttempts.Value ?? current.LockoutMaxAttempts,
        LockoutMinutes = c.LockoutMinutes.Value ?? current.LockoutMinutes,
        LockoutBackoff = c.LockoutBackoff.Value ?? current.LockoutBackoff,
        LockoutMaxMinutes = c.LockoutMaxMinutes.Value ?? current.LockoutMaxMinutes,
        SessionIdleTimeoutMinutes = c.SessionIdleTimeoutMinutes.HasValue ? c.SessionIdleTimeoutMinutes.Value : current.SessionIdleTimeoutMinutes,
        MaxConcurrentSessions = c.SessionMaxConcurrentSessions.HasValue ? c.SessionMaxConcurrentSessions.Value : current.MaxConcurrentSessions,
        SessionAbsoluteTimeoutHours = c.SessionAbsoluteTimeoutHours.HasValue ? c.SessionAbsoluteTimeoutHours.Value : current.SessionAbsoluteTimeoutHours,
        TwoFactorRoles = MergeTwoFactorRoles(current, c),
        AllowedMfaMethods = c.TwoFactorAllowedMethods.Value ?? current.AllowedMfaMethods,
        MfaGracePeriodHours = c.TwoFactorGracePeriodHours.Value ?? current.MfaGracePeriodHours,
        AllowedCountriesIso = c.AllowedCountries.Value is { } countries ? [.. countries.Select(x => x.ToUpperInvariant())] : current.AllowedCountriesIso,
        AllowedIpCidrs = c.AllowedIps.Value ?? current.AllowedIpCidrs,
        SsoOnly = c.SsoOnly.Value ?? current.SsoOnly,
    };

    private static IReadOnlyList<string> MergeTwoFactorRoles(SecurityPolicyValues current, UpdateSecurityPolicyCommand c)
    {
        var requested = c.TwoFactorRoles.Value;
        return c.TwoFactorRequireFor.Value switch
        {
            TwoFactorModes.None => [],
            TwoFactorModes.All => [TwoFactorRequirement.EveryMember],
            TwoFactorModes.Roles => requested ?? [.. current.TwoFactorRoles.Where(r => !string.Equals(r, TwoFactorRequirement.EveryMember, StringComparison.Ordinal))],
            _ => requested ?? current.TwoFactorRoles,
        };
    }

    private async Task<SecurityPolicyDto> HandleCoreAsync(UpdateSecurityPolicyCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var rows = await policies.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var entity = rows.Count > 0 ? rows[0] : new TenantSecurityPolicy();
        var merged = Merge(entity.Values, command);

        await EnsureNoSelfLockoutAsync(merged, tenantId, userId, cancellationToken).ConfigureAwait(false);
        entity.Apply(merged);
        if (rows.Count == 0)
        {
            entity.AssignTenant(tenantId);
            await policies.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(entity);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PolicyUpdated }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SecurityPolicyDto.From(entity.Values);
    }

    private async Task EnsureNoSelfLockoutAsync(SecurityPolicyValues policy, Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        if (policy.AllowedIpCidrs.Count > 0 && !policy.AllowedIpCidrs.Any(range => Cidr.Contains(range, client.IpAddress)) && !currentUser.IsPlatformAdmin)
        {
            throw RequestValidationException.ForField("conditional_access.allowed_ips", "The allowed ranges must include your current address.");
        }

        if (policy.TwoFactorRoles.Count > 0 && !currentUser.IsPlatformAdmin)
        {
            var own = await memberships.ListAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
            var required = policy.TwoFactorRoles.Contains(TwoFactorRequirement.EveryMember, StringComparer.Ordinal)
                || own.Any(m => policy.TwoFactorRoles.Contains(m.Role, StringComparer.Ordinal));
            var state = await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false);
            if (required && !state.Enabled)
            {
                throw RequestValidationException.ForField("two_factor.require_for", "Enable your own second factor before requiring it.");
            }
        }

        if (policy.SsoOnly && !await SsoReadyAsync(tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("sso_only", "Enable a single sign-on provider before refusing password sign-in.");
        }
    }

    private async Task<bool> SsoReadyAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await ssoProviders.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false)
        || await samlProviders.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false);
}
