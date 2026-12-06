// <copyright file="AccountInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// The view of an account needed by the authentication use cases.
/// </summary>
public sealed record AccountInfo
{
    /// <summary>
    /// Gets the account identifier.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the preferred locale.
    /// </summary>
    public required string Locale { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets a value indicating whether the e-mail address was verified.
    /// </summary>
    public bool EmailConfirmed { get; init; }

    /// <summary>
    /// Gets a value indicating whether a second factor is enabled.
    /// </summary>
    public bool TwoFactorEnabled { get; init; }

    /// <summary>
    /// Gets a value indicating whether the user is a platform administrator.
    /// </summary>
    public bool IsPlatformAdmin { get; init; }

    /// <summary>
    /// Gets the tenant the user switched to last.
    /// </summary>
    public Guid? PreferredTenantId { get; init; }

    /// <summary>
    /// Gets the instant the password was last changed (UTC).
    /// </summary>
    public DateTime? PasswordChangedAt { get; init; }
}
