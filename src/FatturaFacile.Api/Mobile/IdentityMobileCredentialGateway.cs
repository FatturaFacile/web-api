// <copyright file="IdentityMobileCredentialGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// <see cref="IMobileCredentialGateway"/> over ASP.NET Core Identity: the password check counts a failure towards the lockout of the
/// account.
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="signIn">The sign-in manager.</param>
public sealed class IdentityMobileCredentialGateway(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : IMobileCredentialGateway
{
    /// <inheritdoc/>
    public Task<MobileCredentialResult> VerifyAsync(string email, string password, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(password);
        return VerifyCoreAsync(email, password);
    }

    private async Task<MobileCredentialResult> VerifyCoreAsync(string email, string password)
    {
        var user = await users.FindByEmailAsync(email.Trim()).ConfigureAwait(false);
        if (user is null)
        {
            return new MobileCredentialResult(MobileCredentialStatus.Invalid);
        }

        var result = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true).ConfigureAwait(false);
        if (result.IsLockedOut)
        {
            return new MobileCredentialResult(MobileCredentialStatus.LockedOut);
        }

        if (!result.Succeeded)
        {
            return new MobileCredentialResult(MobileCredentialStatus.Invalid);
        }

        var allowed = user.IsActive && user.EmailConfirmed;
        return new MobileCredentialResult(allowed ? MobileCredentialStatus.Verified : MobileCredentialStatus.NotAllowed, allowed ? user.Id : null, allowed ? user.ActiveTenantId : null);
    }
}
