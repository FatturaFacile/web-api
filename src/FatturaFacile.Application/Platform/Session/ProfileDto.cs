// <copyright file="ProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// The profile of the caller (Laravel "GET /api/v1/auth/profile").
/// </summary>
public sealed record ProfileDto
{
    /// <summary>
    /// Gets the user identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// Gets the phone number, when known.
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// Gets the preferred locale.
    /// </summary>
    public required string Locale { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets a value indicating whether the user is a platform administrator.
    /// </summary>
    public bool IsPlatformAdmin { get; init; }

    /// <summary>
    /// Gets the granular permissions of the caller in the active tenant.
    /// </summary>
    public required IReadOnlyList<string> Permissions { get; init; }

    /// <summary>
    /// Gets the active tenant, when any.
    /// </summary>
    public ActiveTenantDto? ActiveTenant { get; init; }

    /// <summary>
    /// Gets every tenant the caller belongs to.
    /// </summary>
    public required IReadOnlyList<TenantMembershipDto> Tenants { get; init; }
}
