// <copyright file="NotificationUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The signed-in person whose notifications are handled.</summary>
/// <param name="currentUser">The caller.</param>
public sealed class NotificationUser(ICurrentUserService currentUser)
{
    /// <summary>Gets the user identifier.</summary>
    /// <returns>The identifier.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is anonymous.</exception>
    public Guid RequireId() => currentUser.UserId ?? throw new ForbiddenAccessException("A signed-in user is required.");
}
