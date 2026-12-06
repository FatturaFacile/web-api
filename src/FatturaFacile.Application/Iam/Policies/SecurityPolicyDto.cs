// <copyright file="SecurityPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// The security policy of a tenant, grouped as the settings screen shows it.
/// </summary>
public sealed record SecurityPolicyDto
{
    /// <summary>
    /// Gets the password rules.
    /// </summary>
    public required PasswordSection Password { get; init; }

    /// <summary>
    /// Gets the lockout rules.
    /// </summary>
    public required LockoutSection Lockout { get; init; }

    /// <summary>
    /// Gets the session rules.
    /// </summary>
    public required SessionSection Session { get; init; }

    /// <summary>
    /// Gets the second factor rules.
    /// </summary>
    public required TwoFactorSection TwoFactor { get; init; }

    /// <summary>
    /// Gets the conditional access rules.
    /// </summary>
    public required ConditionalAccessSection ConditionalAccess { get; init; }

    /// <summary>
    /// Gets a value indicating whether password sign-in is refused in favour of single sign-on.
    /// </summary>
    public bool SsoOnly { get; init; }

    /// <summary>
    /// Creates the DTO of a policy.
    /// </summary>
    /// <param name="policy">The policy.</param>
    /// <returns>The DTO.</returns>
    public static SecurityPolicyDto From(SecurityPolicyValues policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return new SecurityPolicyDto
        {
            Password = new PasswordSection(policy.PasswordMinLength, policy.PasswordRequireMixedCase, policy.PasswordRequireNumbers, policy.PasswordRequireSymbols, policy.PasswordHistoryCount, policy.PasswordMaxAgeDays, policy.PasswordCheckBreached),
            Lockout = new LockoutSection(policy.LockoutMaxAttempts, policy.LockoutMinutes, policy.LockoutBackoff, policy.LockoutMaxMinutes),
            Session = new SessionSection(policy.SessionIdleTimeoutMinutes, policy.MaxConcurrentSessions, policy.SessionAbsoluteTimeoutHours),
            TwoFactor = new TwoFactorSection(ModeOf(policy), [.. policy.TwoFactorRoles.Where(r => !string.Equals(r, "*", StringComparison.Ordinal))], policy.AllowedMfaMethods, policy.MfaGracePeriodHours),
            ConditionalAccess = new ConditionalAccessSection(policy.AllowedCountriesIso, policy.AllowedIpCidrs),
            SsoOnly = policy.SsoOnly,
        };
    }

    private static string ModeOf(SecurityPolicyValues policy)
    {
        var everyone = policy.TwoFactorRoles.Contains("*", StringComparer.Ordinal);
        return policy.TwoFactorRoles.Count switch
        {
            0 => TwoFactorModes.None,
            _ when everyone => TwoFactorModes.All,
            _ => TwoFactorModes.Roles,
        };
    }

    /// <summary>
    /// The password rules.
    /// </summary>
    /// <param name="MinLength">The minimum length.</param>
    /// <param name="RequireMixedCase">Whether upper and lower case letters are required.</param>
    /// <param name="RequireNumbers">Whether a digit is required.</param>
    /// <param name="RequireSymbols">Whether a symbol is required.</param>
    /// <param name="HistoryCount">The number of previous passwords that cannot be reused.</param>
    /// <param name="MaxAgeDays">The password lifetime in days.</param>
    /// <param name="CheckBreached">Whether breached passwords are refused.</param>
    public sealed record PasswordSection(int MinLength, bool RequireMixedCase, bool RequireNumbers, bool RequireSymbols, int HistoryCount, int? MaxAgeDays, bool CheckBreached);

    /// <summary>
    /// The lockout rules.
    /// </summary>
    /// <param name="MaxAttempts">The failed attempts that lock an account (0 disables it).</param>
    /// <param name="Minutes">The lockout duration.</param>
    /// <param name="Backoff">Whether the duration grows with repeated lockouts.</param>
    /// <param name="MaxMinutes">The cap of the growing duration.</param>
    public sealed record LockoutSection(int MaxAttempts, int Minutes, bool Backoff, int MaxMinutes);

    /// <summary>
    /// The session rules.
    /// </summary>
    /// <param name="IdleTimeoutMinutes">The idle timeout.</param>
    /// <param name="MaxConcurrentSessions">The maximum number of concurrent sessions.</param>
    /// <param name="AbsoluteTimeoutHours">The absolute lifetime in hours.</param>
    public sealed record SessionSection(int? IdleTimeoutMinutes, int? MaxConcurrentSessions, int? AbsoluteTimeoutHours);

    /// <summary>
    /// The second factor rules.
    /// </summary>
    /// <param name="RequireFor">"none", "all" or "roles".</param>
    /// <param name="Roles">The roles that must use a second factor when <paramref name="RequireFor"/> is "roles".</param>
    /// <param name="AllowedMethods">The allowed methods.</param>
    /// <param name="GracePeriodHours">The grace period in hours.</param>
    public sealed record TwoFactorSection(string RequireFor, IReadOnlyList<string> Roles, IReadOnlyList<string> AllowedMethods, int GracePeriodHours);

    /// <summary>
    /// The conditional access rules.
    /// </summary>
    /// <param name="AllowedCountries">The allowed ISO country codes.</param>
    /// <param name="AllowedIps">The allowed CIDR ranges.</param>
    public sealed record ConditionalAccessSection(IReadOnlyList<string> AllowedCountries, IReadOnlyList<string> AllowedIps);
}
