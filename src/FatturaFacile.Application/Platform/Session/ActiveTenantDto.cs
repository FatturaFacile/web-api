// <copyright file="ActiveTenantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// The active tenant of the caller, with the role held in it.
/// </summary>
public sealed record ActiveTenantDto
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
    /// Gets the tenant country.
    /// </summary>
    public required string Country { get; init; }

    /// <summary>
    /// Gets the role of the caller in the tenant.
    /// </summary>
    public required string Role { get; init; }
}
