// <copyright file="SystemCurrentUserService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Infrastructure.Tenancy;

/// <summary>
/// The default <see cref="ICurrentUserService"/> for code that runs without a signed-in user (seeding, background
/// work). Hosts replace it with their own implementation (HTTP user, WPF session).
/// </summary>
public sealed class SystemCurrentUserService : ICurrentUserService
{
    /// <inheritdoc/>
    public Guid? UserId => null;

    /// <inheritdoc/>
    public bool IsAuthenticated => false;

    /// <inheritdoc/>
    public string? Email => null;

    /// <inheritdoc/>
    public bool IsPlatformAdmin => false;

    /// <inheritdoc/>
    public string? Locale => null;
}
