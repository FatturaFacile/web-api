// <copyright file="SecurityPolicyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Policies;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Reads the nested body of "PUT settings/security/policy" (sections "password", "lockout", "session", "two_factor" and
/// "conditional_access") with partial-update semantics.
/// </summary>
public static class SecurityPolicyPayload
{
    /// <summary>
    /// Builds the command from the request body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The field reader collecting the type errors.</param>
    /// <returns>The command.</returns>
    public static UpdateSecurityPolicyCommand Read(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var password = Section(body, "password", reader);
        var lockout = Section(body, "lockout", reader);
        var session = Section(body, "session", reader);
        var twoFactor = Section(body, "two_factor", reader);
        var access = Section(body, "conditional_access", reader);
        return new UpdateSecurityPolicyCommand
        {
            PasswordMinLength = reader.ReadInt(password, "min_length", "password.min_length"),
            PasswordRequireMixedCase = reader.ReadBoolean(password, "require_mixed_case", "password.require_mixed_case"),
            PasswordRequireNumbers = reader.ReadBoolean(password, "require_numbers", "password.require_numbers"),
            PasswordRequireSymbols = reader.ReadBoolean(password, "require_symbols", "password.require_symbols"),
            PasswordHistoryCount = reader.ReadInt(password, "history_count", "password.history_count"),
            PasswordMaxAgeDays = reader.ReadInt(password, "max_age_days", "password.max_age_days"),
            PasswordCheckBreached = reader.ReadBoolean(password, "check_breached", "password.check_breached"),
            LockoutMaxAttempts = reader.ReadInt(lockout, "max_attempts", "lockout.max_attempts"),
            LockoutMinutes = reader.ReadInt(lockout, "minutes", "lockout.minutes"),
            LockoutBackoff = reader.ReadBoolean(lockout, "backoff", "lockout.backoff"),
            LockoutMaxMinutes = reader.ReadInt(lockout, "max_minutes", "lockout.max_minutes"),
            SessionIdleTimeoutMinutes = reader.ReadInt(session, "idle_timeout_minutes", "session.idle_timeout_minutes"),
            SessionMaxConcurrentSessions = reader.ReadInt(session, "max_concurrent_sessions", "session.max_concurrent_sessions"),
            SessionAbsoluteTimeoutHours = reader.ReadInt(session, "absolute_timeout_hours", "session.absolute_timeout_hours"),
            TwoFactorRequireFor = reader.ReadString(twoFactor, "require_for", "two_factor.require_for"),
            TwoFactorRoles = reader.ReadStringList(twoFactor, "roles"),
            TwoFactorAllowedMethods = reader.ReadStringList(twoFactor, "allowed_methods"),
            TwoFactorGracePeriodHours = reader.ReadInt(twoFactor, "grace_period_hours", "two_factor.grace_period_hours"),
            AllowedCountries = reader.ReadStringList(access, "allowed_countries"),
            AllowedIps = reader.ReadStringList(access, "allowed_ips"),
            SsoOnly = reader.ReadBoolean(body, "sso_only"),
        };
    }

    private static JsonElement Section(JsonElement body, string name, JsonFieldReader reader)
    {
        var section = reader.ReadStructure(body, name);
        return section.HasValue && section.Value is { ValueKind: JsonValueKind.Object } element ? element : default;
    }
}
