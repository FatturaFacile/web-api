// <copyright file="TenantMembershipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// A tenant the caller belongs to, with role and granular permissions.
/// </summary>
public sealed record TenantMembershipDto
{
    /// <summary>
    /// Gets the tenant identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the tenant name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the role of the caller in the tenant.
    /// </summary>
    public required string Role { get; init; }

    /// <summary>
    /// Gets the granular permissions of the caller in the tenant.
    /// </summary>
    public required IReadOnlyList<string> Permissions { get; init; }
}
