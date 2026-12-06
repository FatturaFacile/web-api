// <copyright file="GetSecurityPostureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="GetSecurityPostureQuery"/>.
/// </summary>
/// <param name="policies">The policy provider.</param>
/// <param name="reader">The member reader.</param>
/// <param name="ssoProviders">The OpenID Connect provider repository.</param>
/// <param name="samlProviders">The SAML provider repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class GetSecurityPostureQueryHandler(
    ISecurityPolicyProvider policies,
    MfaMemberReader reader,
    IRepository<SsoProvider> ssoProviders,
    IRepository<SamlProvider> samlProviders,
    ITenantProvider tenantProvider) : IRequestHandler<GetSecurityPostureQuery, SecurityPostureDto>
{
    /// <summary>
    /// The coverage of second factor enrolment that satisfies the "mfa_coverage" check, in percent.
    /// </summary>
    public const int RequiredCoveragePercent = 80;

    /// <inheritdoc/>
    public Task<SecurityPostureDto> Handle(GetSecurityPostureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static string GradeOf(int score) => score switch
    {
        >= 90 => "A",
        >= 75 => "B",
        >= 60 => "C",
        >= 40 => "D",
        _ => "E",
    };

    private async Task<SecurityPostureDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var members = (await reader.ListAsync(tenantId, cancellationToken).ConfigureAwait(false)).Where(m => !m.Suspended).ToList();
        var enrolled = members.Count(m => m.TwoFactorEnabled);
        var coverage = new MfaReportResult([], 0, 1, 1, members.Count, enrolled).CoveragePercent;
        var sso = await ssoProviders.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false)
            || await samlProviders.AnyAsync(p => p.TenantId == tenantId && p.Enabled, cancellationToken).ConfigureAwait(false);

        List<SecurityPostureDto.Check> checks =
        [
            new("password_length", policy.PasswordMinLength >= 12, 15),
            new("password_complexity", policy.PasswordRequireMixedCase && policy.PasswordRequireNumbers && policy.PasswordRequireSymbols, 10),
            new("password_history", policy.PasswordHistoryCount >= 5, 5),
            new("password_rotation", policy.PasswordMaxAgeDays is not null, 5),
            new("lockout", policy.LockoutMaxAttempts > 0, 15),
            new("session_timeout", policy.SessionIdleTimeoutMinutes is not null, 10),
            new("two_factor_required", policy.TwoFactorRoles.Count > 0, 20),
            new("mfa_coverage", coverage >= RequiredCoveragePercent, 10),
            new("single_sign_on", sso, 10),
        ];
        var score = checks.Where(c => c.Passed).Sum(c => c.Weight);
        return new SecurityPostureDto(score, GradeOf(score), checks, new SecurityPostureDto.MfaCoverage(members.Count, enrolled, coverage));
    }
}
