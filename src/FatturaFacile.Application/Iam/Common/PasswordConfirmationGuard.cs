// <copyright file="PasswordConfirmationGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Requires the signed-in user to confirm the current password before a sensitive action (Laravel
/// "ConfirmedPasswordRequest").
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="accounts">The account gateway.</param>
public sealed class PasswordConfirmationGuard(ICurrentUserService currentUser, IAccountGateway accounts)
{
    /// <summary>
    /// Checks the password of the signed-in user.
    /// </summary>
    /// <param name="currentPassword">The password the user typed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the signed-in user.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in (HTTP 401).</exception>
    /// <exception cref="RequestValidationException">The password is wrong (HTTP 422 on "current_password").</exception>
    public async Task<Guid> RequireAsync(string? currentPassword, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var matches = !string.IsNullOrEmpty(currentPassword)
            && await accounts.CheckPasswordAsync(userId, currentPassword, cancellationToken).ConfigureAwait(false);
        return matches ? userId : throw RequestValidationException.ForField("current_password", "The current password is incorrect.");
    }
}
