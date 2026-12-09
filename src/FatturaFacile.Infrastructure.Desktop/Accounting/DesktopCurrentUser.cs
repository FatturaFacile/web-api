// <copyright file="DesktopCurrentUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// The current user of the module ledger on the desktop: the user signed in to the desktop session, seen through the module
/// abstraction so the journal rows record who posted them.
/// </summary>
/// <param name="session">The desktop session user.</param>
public sealed class DesktopCurrentUser(FatturaFacile.Application.Common.Interfaces.ICurrentUserService session) : ICurrentUserService
{
    /// <inheritdoc/>
    public Guid? UserId => session.User?.UserId;

    /// <inheritdoc/>
    public bool IsAuthenticated => session.IsAuthenticated;

    /// <inheritdoc/>
    public string? Email => null;

    /// <inheritdoc/>
    public bool IsPlatformAdmin => session.User?.IsSystemAdministrator ?? false;

    /// <inheritdoc/>
    public string? Locale => null;
}
