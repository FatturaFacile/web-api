// <copyright file="RoleErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The refusals of role management.</summary>
public static class RoleErrors
{
    /// <summary>A built-in role cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException SystemRoleReadOnly() => new("system_role_read_only", "System roles cannot be modified.");

    /// <summary>A role still assigned cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RoleInUse() => new("role_in_use", "The role is still assigned to users.");

    /// <summary>A permission is not declared.</summary>
    /// <param name="permission">The permission.</param>
    /// <returns>The exception.</returns>
    public static ConflictException UnknownPermission(string permission) =>
        new("unknown_permission", $"Unknown permission [{permission}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["permission"] = permission });

    /// <summary>A role identifier matches no role of the company.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException UnknownRole() => new("unknown_role", "Unknown role.");

    /// <summary>The change would give more than the actor holds, or change the actor.</summary>
    /// <param name="message">What was refused.</param>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Escalation(string message) => new("privilege_escalation", message);

    /// <summary>The company would be left without an owner.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException LastOwner() => new("last_owner", "The last owner of a tenant cannot be removed.");

    /// <summary>The sessions of the actor are ended from their own profile.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException OwnSessions() => new("own_sessions", "Use the profile to end your own sessions.");
}
