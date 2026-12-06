// <copyright file="SecurityPolicyValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Iam;

/// <summary>
/// The value of a tenant security policy. The defaults are the Laravel column defaults and apply to tenants that never
/// saved a policy and to flows without a tenant (password reset, registration).
/// </summary>
public sealed record SecurityPolicyValues
{
    /// <summary>
    /// Gets the shared default policy.
    /// </summary>
    public static SecurityPolicyValues Default { get; } = new();

    /// <summary>
    /// Gets the minimum password length.
    /// </summary>
    public int PasswordMinLength { get; init; } = 10;

    /// <summary>
    /// Gets a value indicating whether a password needs upper and lower case letters.
    /// </summary>
    public bool PasswordRequireMixedCase { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether a password needs a digit.
    /// </summary>
    public bool PasswordRequireNumbers { get; init; } = true;

    /// <summary>
    /// Gets a value indicating whether a password needs a symbol.
    /// </summary>
    public bool PasswordRequireSymbols { get; init; } = true;

    /// <summary>
    /// Gets the number of previous passwords that cannot be reused (0 disables the check).
    /// </summary>
    public int PasswordHistoryCount { get; init; }

    /// <summary>
    /// Gets the password lifetime in days, or <see langword="null"/> when passwords never expire.
    /// </summary>
    public int? PasswordMaxAgeDays { get; init; }

    /// <summary>
    /// Gets a value indicating whether passwords are checked against known breaches.
    /// </summary>
    public bool PasswordCheckBreached { get; init; }

    /// <summary>
    /// Gets the failed attempts that lock an account (0 disables the lockout).
    /// </summary>
    public int LockoutMaxAttempts { get; init; }

    /// <summary>
    /// Gets the lockout duration in minutes.
    /// </summary>
    public int LockoutMinutes { get; init; } = 15;

    /// <summary>
    /// Gets a value indicating whether the lockout duration grows with repeated lockouts.
    /// </summary>
    public bool LockoutBackoff { get; init; }

    /// <summary>
    /// Gets the cap of the growing lockout duration in minutes.
    /// </summary>
    public int LockoutMaxMinutes { get; init; } = 1440;

    /// <summary>
    /// Gets the idle timeout of a session in minutes.
    /// </summary>
    public int? SessionIdleTimeoutMinutes { get; init; }

    /// <summary>
    /// Gets the maximum number of concurrent sessions of a user.
    /// </summary>
    public int? MaxConcurrentSessions { get; init; }

    /// <summary>
    /// Gets the absolute lifetime of a session in hours.
    /// </summary>
    public int? SessionAbsoluteTimeoutHours { get; init; }

    /// <summary>
    /// Gets the roles that must use a second factor; "*" stands for every member and an empty list for nobody.
    /// </summary>
    public IReadOnlyList<string> TwoFactorRoles { get; init; } = [];

    /// <summary>
    /// Gets the second factor methods members may enrol (empty means every method).
    /// </summary>
    public IReadOnlyList<string> AllowedMfaMethods { get; init; } = [];

    /// <summary>
    /// Gets the grace period in hours before a required second factor is enforced.
    /// </summary>
    public int MfaGracePeriodHours { get; init; }

    /// <summary>
    /// Gets the ISO country codes allowed to sign in (empty means any).
    /// </summary>
    public IReadOnlyList<string> AllowedCountriesIso { get; init; } = [];

    /// <summary>
    /// Gets the CIDR ranges allowed to sign in (empty means any).
    /// </summary>
    public IReadOnlyList<string> AllowedIpCidrs { get; init; } = [];

    /// <summary>
    /// Gets a value indicating whether password sign-in is refused in favour of single sign-on.
    /// </summary>
    public bool SsoOnly { get; init; }
}
