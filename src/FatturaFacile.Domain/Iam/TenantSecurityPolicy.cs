// <copyright file="TenantSecurityPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The security policy of a tenant (table "tenant_security_policies"): password rules, lockout, sessions, second
/// factor and conditional access.
/// </summary>
public sealed class TenantSecurityPolicy : BaseEnterpriseEntity, ITenantEntity
{
    private readonly List<string> _twoFactorRoles = [];
    private readonly List<string> _allowedMfaMethods = [];
    private readonly List<string> _allowedCountries = [];
    private readonly List<string> _allowedIpCidrs = [];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the minimum password length.
    /// </summary>
    public int PasswordMinLength { get; private set; } = SecurityPolicyValues.Default.PasswordMinLength;

    /// <summary>
    /// Gets a value indicating whether a password needs mixed case.
    /// </summary>
    public bool PasswordRequireMixedCase { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether a password needs digits.
    /// </summary>
    public bool PasswordRequireNumbers { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether a password needs symbols.
    /// </summary>
    public bool PasswordRequireSymbols { get; private set; } = true;

    /// <summary>
    /// Gets the number of remembered passwords.
    /// </summary>
    public int PasswordHistoryCount { get; private set; }

    /// <summary>
    /// Gets the password lifetime in days.
    /// </summary>
    public int? PasswordMaxAgeDays { get; private set; }

    /// <summary>
    /// Gets a value indicating whether breached passwords are refused.
    /// </summary>
    public bool PasswordCheckBreached { get; private set; }

    /// <summary>
    /// Gets the failed attempts that lock an account.
    /// </summary>
    public int LockoutMaxAttempts { get; private set; }

    /// <summary>
    /// Gets the lockout duration in minutes.
    /// </summary>
    public int LockoutMinutes { get; private set; } = SecurityPolicyValues.Default.LockoutMinutes;

    /// <summary>
    /// Gets a value indicating whether the lockout grows.
    /// </summary>
    public bool LockoutBackoff { get; private set; }

    /// <summary>
    /// Gets the cap of the lockout duration in minutes.
    /// </summary>
    public int LockoutMaxMinutes { get; private set; } = SecurityPolicyValues.Default.LockoutMaxMinutes;

    /// <summary>
    /// Gets the idle timeout in minutes.
    /// </summary>
    public int? SessionIdleTimeoutMinutes { get; private set; }

    /// <summary>
    /// Gets the maximum number of concurrent sessions.
    /// </summary>
    public int? MaxConcurrentSessions { get; private set; }

    /// <summary>
    /// Gets the absolute session lifetime in hours.
    /// </summary>
    public int? SessionAbsoluteTimeoutHours { get; private set; }

    /// <summary>
    /// Gets the roles that must use a second factor.
    /// </summary>
    public IReadOnlyList<string> TwoFactorRoles => _twoFactorRoles.AsReadOnly();

    /// <summary>
    /// Gets the allowed second factor methods.
    /// </summary>
    public IReadOnlyList<string> AllowedMfaMethods => _allowedMfaMethods.AsReadOnly();

    /// <summary>
    /// Gets the grace period of a required second factor in hours.
    /// </summary>
    public int MfaGracePeriodHours { get; private set; }

    /// <summary>
    /// Gets the allowed ISO country codes.
    /// </summary>
    public IReadOnlyList<string> AllowedCountriesIso => _allowedCountries.AsReadOnly();

    /// <summary>
    /// Gets the allowed CIDR ranges.
    /// </summary>
    public IReadOnlyList<string> AllowedIpCidrs => _allowedIpCidrs.AsReadOnly();

    /// <summary>
    /// Gets a value indicating whether password sign-in is refused.
    /// </summary>
    public bool SsoOnly { get; private set; }

    /// <summary>
    /// Gets the current policy as a value object.
    /// </summary>
    public SecurityPolicyValues Values => new()
    {
        PasswordMinLength = PasswordMinLength,
        PasswordRequireMixedCase = PasswordRequireMixedCase,
        PasswordRequireNumbers = PasswordRequireNumbers,
        PasswordRequireSymbols = PasswordRequireSymbols,
        PasswordHistoryCount = PasswordHistoryCount,
        PasswordMaxAgeDays = PasswordMaxAgeDays,
        PasswordCheckBreached = PasswordCheckBreached,
        LockoutMaxAttempts = LockoutMaxAttempts,
        LockoutMinutes = LockoutMinutes,
        LockoutBackoff = LockoutBackoff,
        LockoutMaxMinutes = LockoutMaxMinutes,
        SessionIdleTimeoutMinutes = SessionIdleTimeoutMinutes,
        MaxConcurrentSessions = MaxConcurrentSessions,
        SessionAbsoluteTimeoutHours = SessionAbsoluteTimeoutHours,
        TwoFactorRoles = [.. _twoFactorRoles],
        AllowedMfaMethods = [.. _allowedMfaMethods],
        MfaGracePeriodHours = MfaGracePeriodHours,
        AllowedCountriesIso = [.. _allowedCountries],
        AllowedIpCidrs = [.. _allowedIpCidrs],
        SsoOnly = SsoOnly,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the policy with a value.
    /// </summary>
    /// <param name="values">The new policy.</param>
    public void Apply(SecurityPolicyValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        PasswordMinLength = values.PasswordMinLength;
        PasswordRequireMixedCase = values.PasswordRequireMixedCase;
        PasswordRequireNumbers = values.PasswordRequireNumbers;
        PasswordRequireSymbols = values.PasswordRequireSymbols;
        PasswordHistoryCount = values.PasswordHistoryCount;
        PasswordMaxAgeDays = values.PasswordMaxAgeDays;
        PasswordCheckBreached = values.PasswordCheckBreached;
        LockoutMaxAttempts = values.LockoutMaxAttempts;
        LockoutMinutes = values.LockoutMinutes;
        LockoutBackoff = values.LockoutBackoff;
        LockoutMaxMinutes = values.LockoutMaxMinutes;
        SessionIdleTimeoutMinutes = values.SessionIdleTimeoutMinutes;
        MaxConcurrentSessions = values.MaxConcurrentSessions;
        SessionAbsoluteTimeoutHours = values.SessionAbsoluteTimeoutHours;
        MfaGracePeriodHours = values.MfaGracePeriodHours;
        SsoOnly = values.SsoOnly;
        Replace(_twoFactorRoles, values.TwoFactorRoles);
        Replace(_allowedMfaMethods, values.AllowedMfaMethods);
        Replace(_allowedCountries, values.AllowedCountriesIso);
        Replace(_allowedIpCidrs, values.AllowedIpCidrs);
    }

    private static void Replace(List<string> target, IReadOnlyList<string> source)
    {
        // Copied first: the values of the policy are views of its own lists.
        string[] copy = [.. source.Distinct(StringComparer.Ordinal)];
        target.Clear();
        target.AddRange(copy);
    }
}
