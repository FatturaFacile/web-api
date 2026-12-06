// <copyright file="TenantMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.TenantUsers;

/// <summary>
/// A member of the active tenant with the state of the account and of the membership.
/// </summary>
public sealed record TenantMemberDto
{
    /// <summary>
    /// Gets the user identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the account is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account is locked out now.
    /// </summary>
    public bool Locked { get; init; }

    /// <summary>
    /// Gets the end of the lockout, only while it lasts.
    /// </summary>
    public DateTime? LockedUntil { get; init; }

    /// <summary>
    /// Gets the consecutive failed sign-ins.
    /// </summary>
    public int FailedAttempts { get; init; }

    /// <summary>
    /// Gets the role in the tenant.
    /// </summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the membership is suspended.
    /// </summary>
    public bool Suspended { get; init; }

    /// <summary>
    /// Gets the permission grants of the membership.
    /// </summary>
    public IReadOnlyList<string> Permissions { get; init; } = [];

    /// <summary>
    /// Gets the modules whose level differs from the default: "blocked", "read" or "write".
    /// </summary>
    public IReadOnlyDictionary<string, string> Modules { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the custom role of the membership; custom roles are not migrated yet, so it is always <see langword="null"/>.
    /// </summary>
    public Guid? CustomRoleId { get; init; }

    /// <summary>
    /// Gets the access teams of the member; teams are not migrated yet, so the list is always empty.
    /// </summary>
    public IReadOnlyList<Guid> TeamIds { get; init; } = [];

    /// <summary>
    /// Gets the creation instant of the account.
    /// </summary>
    public DateTime? CreatedAt { get; init; }
}
