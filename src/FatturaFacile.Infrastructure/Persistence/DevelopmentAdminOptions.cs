// <copyright file="DevelopmentAdminOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// The administrator account seeded with the development data (local development only).
/// </summary>
public sealed class DevelopmentAdminOptions
{
    /// <summary>
    /// Gets or sets the e-mail address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    public string Name { get; set; } = "Development Administrator";
}
