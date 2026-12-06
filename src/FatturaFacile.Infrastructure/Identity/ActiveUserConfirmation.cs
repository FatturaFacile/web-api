// <copyright file="ActiveUserConfirmation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// Sign-in gate (enabled by "SignInOptions.RequireConfirmedAccount"): only active, non-deleted accounts can sign in,
/// whatever the authentication flow (cookie or bearer).
/// </summary>
public sealed class ActiveUserConfirmation : IUserConfirmation<ApplicationUser>
{
    /// <inheritdoc/>
    public Task<bool> IsConfirmedAsync(UserManager<ApplicationUser> manager, ApplicationUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.IsActive && !user.IsDeleted);
    }
}
