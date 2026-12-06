// <copyright file="UpdateSecurityPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Updates the supplied parts of the security policy of the active tenant; an absent field keeps its value and an
/// explicit null clears the nullable ones.
/// </summary>
public sealed record UpdateSecurityPolicyCommand : ICommand<SecurityPolicyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the minimum password length (8 to 128).
    /// </summary>
    public Optional<int?> PasswordMinLength { get; init; }

    /// <summary>
    /// Gets a value indicating whether mixed case is required.
    /// </summary>
    public Optional<bool?> PasswordRequireMixedCase { get; init; }

    /// <summary>
    /// Gets a value indicating whether a digit is required.
    /// </summary>
    public Optional<bool?> PasswordRequireNumbers { get; init; }

    /// <summary>
    /// Gets a value indicating whether a symbol is required.
    /// </summary>
    public Optional<bool?> PasswordRequireSymbols { get; init; }

    /// <summary>
    /// Gets the number of remembered passwords (0 to 24).
    /// </summary>
    public Optional<int?> PasswordHistoryCount { get; init; }

    /// <summary>
    /// Gets the password lifetime in days (1 to 730) or null.
    /// </summary>
    public Optional<int?> PasswordMaxAgeDays { get; init; }

    /// <summary>
    /// Gets a value indicating whether breached passwords are refused.
    /// </summary>
    public Optional<bool?> PasswordCheckBreached { get; init; }

    /// <summary>
    /// Gets the failed attempts that lock an account (0 or 3 to 20).
    /// </summary>
    public Optional<int?> LockoutMaxAttempts { get; init; }

    /// <summary>
    /// Gets the lockout duration in minutes (1 to 1440).
    /// </summary>
    public Optional<int?> LockoutMinutes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the lockout grows.
    /// </summary>
    public Optional<bool?> LockoutBackoff { get; init; }

    /// <summary>
    /// Gets the cap of the growing lockout in minutes (1 to 10080).
    /// </summary>
    public Optional<int?> LockoutMaxMinutes { get; init; }

    /// <summary>
    /// Gets the idle timeout in minutes (5 to 1440) or null.
    /// </summary>
    public Optional<int?> SessionIdleTimeoutMinutes { get; init; }

    /// <summary>
    /// Gets the maximum number of concurrent sessions (1 to 50) or null.
    /// </summary>
    public Optional<int?> SessionMaxConcurrentSessions { get; init; }

    /// <summary>
    /// Gets the absolute session lifetime in hours (1 to 720) or null.
    /// </summary>
    public Optional<int?> SessionAbsoluteTimeoutHours { get; init; }

    /// <summary>
    /// Gets who must use a second factor: "none", "all" or "roles".
    /// </summary>
    public Optional<string?> TwoFactorRequireFor { get; init; }

    /// <summary>
    /// Gets the roles that must use a second factor.
    /// </summary>
    public Optional<IReadOnlyList<string>?> TwoFactorRoles { get; init; }

    /// <summary>
    /// Gets the allowed second factor methods.
    /// </summary>
    public Optional<IReadOnlyList<string>?> TwoFactorAllowedMethods { get; init; }

    /// <summary>
    /// Gets the grace period of a required second factor in hours (0 to 720).
    /// </summary>
    public Optional<int?> TwoFactorGracePeriodHours { get; init; }

    /// <summary>
    /// Gets the allowed ISO country codes.
    /// </summary>
    public Optional<IReadOnlyList<string>?> AllowedCountries { get; init; }

    /// <summary>
    /// Gets the allowed CIDR ranges.
    /// </summary>
    public Optional<IReadOnlyList<string>?> AllowedIps { get; init; }

    /// <summary>
    /// Gets a value indicating whether password sign-in is refused.
    /// </summary>
    public Optional<bool?> SsoOnly { get; init; }
}
