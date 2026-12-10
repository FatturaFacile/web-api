// <copyright file="UserTenantAccessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The access of a user to one company: role, suspension, granular permissions and module levels.
/// </summary>
public sealed class UserTenantAccessDto
{
    /// <summary>
    /// Gets the company identifier.
    /// </summary>
    public Guid TenantId { get; init; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string TenantName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the role key.
    /// </summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the membership is suspended.
    /// </summary>
    public bool Suspended { get; init; }

    /// <summary>
    /// Gets the granular permissions.
    /// </summary>
    public IReadOnlyList<string> Permissions { get; init; } = [];

    /// <summary>
    /// Gets the module access levels that differ from the default ("blocked", "read" or "write").
    /// </summary>
    public IReadOnlyDictionary<string, string> Modules { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
