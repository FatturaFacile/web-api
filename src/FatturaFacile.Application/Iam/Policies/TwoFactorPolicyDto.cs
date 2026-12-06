// <copyright file="TwoFactorPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// The second factor requirement of a tenant.
/// </summary>
/// <param name="RequireTwoFactor">Whether every member must use a second factor.</param>
/// <param name="Roles">The roles that must use a second factor when the requirement is per role.</param>
/// <param name="AllowedMethods">The allowed methods.</param>
/// <param name="GracePeriodHours">The grace period in hours.</param>
public sealed record TwoFactorPolicyDto(bool RequireTwoFactor, IReadOnlyList<string> Roles, IReadOnlyList<string> AllowedMethods, int GracePeriodHours)
{
    /// <summary>
    /// Creates the DTO of a policy.
    /// </summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The DTO.</returns>
    public static TwoFactorPolicyDto From(SecurityPolicyValues policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        var everyone = policy.TwoFactorRoles.Contains(TwoFactorRequirement.EveryMember, StringComparer.Ordinal);
        return new TwoFactorPolicyDto(
            everyone,
            [.. policy.TwoFactorRoles.Where(r => !string.Equals(r, TwoFactorRequirement.EveryMember, StringComparison.Ordinal))],
            policy.AllowedMfaMethods,
            policy.MfaGracePeriodHours);
    }
}
