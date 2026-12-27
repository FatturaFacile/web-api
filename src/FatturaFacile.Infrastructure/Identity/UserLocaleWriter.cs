// <copyright file="UserLocaleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary><see cref="IUserLocaleWriter"/> over the user manager.</summary>
/// <param name="users">The user manager.</param>
public sealed class UserLocaleWriter(UserManager<ApplicationUser> users) : IUserLocaleWriter
{
    /// <inheritdoc/>
    public async Task SetAsync(Guid userId, string locale, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(userId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("User", userId);
        user.Locale = locale;
        var result = await users.UpdateAsync(user).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            throw new ConflictException("user_update_failed", "The account was changed concurrently.");
        }
    }
}
