// <copyright file="UpdateSecurityPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Validates <see cref="UpdateSecurityPolicyCommand"/>.
/// </summary>
public sealed partial class UpdateSecurityPolicyCommandValidator : AbstractValidator<UpdateSecurityPolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSecurityPolicyCommandValidator"/> class.
    /// </summary>
    public UpdateSecurityPolicyCommandValidator()
    {
        Range(r => r.PasswordMinLength, "password.min_length", 8, 128, nullable: false);
        Range(r => r.PasswordHistoryCount, "password.history_count", 0, 24, nullable: false);
        Range(r => r.PasswordMaxAgeDays, "password.max_age_days", 1, 730, nullable: true);
        Range(r => r.LockoutMinutes, "lockout.minutes", 1, 1440, nullable: false);
        Range(r => r.LockoutMaxMinutes, "lockout.max_minutes", 1, 10080, nullable: false);
        Range(r => r.SessionIdleTimeoutMinutes, "session.idle_timeout_minutes", 5, 1440, nullable: true);
        Range(r => r.SessionMaxConcurrentSessions, "session.max_concurrent_sessions", 1, 50, nullable: true);
        Range(r => r.SessionAbsoluteTimeoutHours, "session.absolute_timeout_hours", 1, 720, nullable: true);
        Range(r => r.TwoFactorGracePeriodHours, "two_factor.grace_period_hours", 0, 720, nullable: false);

        _ = When(r => r.LockoutMaxAttempts.HasValue, () =>
            RuleFor(r => r.LockoutMaxAttempts.Value)
                .Must(v => v is 0 or (>= 3 and <= 20))
                .WithMessage("The lockout.max attempts field must be 0 or between 3 and 20.")
                .OverridePropertyName("lockout.max_attempts"));

        _ = When(r => r.TwoFactorRequireFor.HasValue, () =>
            RuleFor(r => r.TwoFactorRequireFor.Value)
                .Must(v => new[] { TwoFactorModes.None, TwoFactorModes.All, TwoFactorModes.Roles }.Contains(v, StringComparer.Ordinal))
                .WithMessage("The selected two_factor.require for is invalid.")
                .OverridePropertyName("two_factor.require_for"));

        List("two_factor.roles", r => r.TwoFactorRoles, 30, RoleKey.IsMatch, "The selected two_factor.roles is invalid.");
        List("two_factor.allowed_methods", r => r.TwoFactorAllowedMethods, 10, value => TwoFactorModes.Methods.Contains(value, StringComparer.Ordinal), "The selected two_factor.allowed methods is invalid.");
        List("conditional_access.allowed_countries", r => r.AllowedCountries, 250, value => CountryCode.IsMatch(value.ToUpperInvariant()), "The selected conditional_access.allowed countries is invalid.");
        List("conditional_access.allowed_ips", r => r.AllowedIps, 100, Cidr.IsValid, "The conditional_access.allowed ips contains an invalid address or CIDR range.");
    }

    [GeneratedRegex("^[a-z][a-z0-9_]{1,49}$", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex RoleKey { get; }

    [GeneratedRegex("^[A-Za-z]{2}$", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex CountryCode { get; }

    private void Range(Func<UpdateSecurityPolicyCommand, Optional<int?>> selector, string name, int min, int max, bool nullable) =>
        _ = When(r => selector(r).HasValue, () =>
            RuleFor(r => selector(r).Value)
                .Must(v => v is null ? nullable : v >= min && v <= max)
                .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The {name.Replace('_', ' ')} field must be between {min} and {max}."))
                .OverridePropertyName(name));

    private void List(string name, Func<UpdateSecurityPolicyCommand, Optional<IReadOnlyList<string>?>> selector, int max, Func<string, bool> isValid, string invalidMessage) =>
        _ = When(r => selector(r).HasValue && selector(r).Value is not null, () =>
        {
            _ = RuleFor(r => selector(r).Value)
                .Must(v => v!.Count <= max)
                .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The {name.Replace('_', ' ')} field must not have more than {max} items."))
                .OverridePropertyName(name);
            _ = RuleFor(r => selector(r).Value)
                .Must(v => v!.All(isValid))
                .WithMessage(invalidMessage)
                .OverridePropertyName(name);
            _ = RuleFor(r => selector(r).Value)
                .Must(v => v!.ToHashSet(StringComparer.OrdinalIgnoreCase).Count == v!.Count)
                .WithMessage($"The {name.Replace('_', ' ')} field has a duplicate value.")
                .OverridePropertyName(name);
        });
}
