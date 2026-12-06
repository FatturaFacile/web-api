// <copyright file="UserInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// The account data of a user, read from the identity store.
/// </summary>
public sealed record UserInfo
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
    /// Gets the tenant the user switched to last, used when a request names no tenant.
    /// </summary>
    public Guid? PreferredTenantId { get; init; }
}
