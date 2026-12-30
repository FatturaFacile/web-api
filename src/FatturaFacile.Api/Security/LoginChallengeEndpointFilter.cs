// <copyright file="LoginChallengeEndpointFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Controllers;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Endpoint filter of the Identity group that turns the password step of "/login" into the Laravel challenge_token
/// handshake: when the credentials are correct and the account has a second factor (and no valid trusted device
/// token in the <see cref="TwoFactorChallengeController.TrustedDeviceHeader"/> header), the answer is a 200 envelope
/// with "two_factor_required", the "challenge_token", the available methods and the expiry instead of a
/// sign-in. Every other case (including a login that already carries an Identity two factor code) is left to the
/// Identity endpoint, which keeps its own failure behaviour.
/// </summary>
public sealed class LoginChallengeEndpointFilter : IEndpointFilter
{
    /// <inheritdoc/>
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return InvokeCoreAsync(context, next);
    }

    private static bool IsTrue(string? value) => bool.TryParse(value, out var flag) && flag;

    private static bool IsLoginPost(HttpContext http) =>
        HttpMethods.IsPost(http.Request.Method)
        && http.Request.Path.Value?.EndsWith("/login", StringComparison.OrdinalIgnoreCase) == true;

    private static bool HasSecondFactorCode(LoginRequest login) =>
        !string.IsNullOrEmpty(login.TwoFactorCode) || !string.IsNullOrEmpty(login.TwoFactorRecoveryCode);

    /// <summary>Signs a trusted device in here: Identity's own login asks for the second factor whatever the device.</summary>
    /// <param name="http">The request.</param>
    /// <param name="login">The credentials.</param>
    /// <param name="trustedDevice">The trusted device token.</param>
    /// <param name="useCookies">Whether to issue the session cookie instead of bearer tokens.</param>
    /// <returns>The sign-in result, or <see langword="null"/> when the device does not sign the account in.</returns>
    private static async Task<IResult?> TrustedSignInAsync(HttpContext http, LoginRequest login, string trustedDevice, bool useCookies)
    {
        if (string.IsNullOrWhiteSpace(trustedDevice))
        {
            return null;
        }

        var sender = http.RequestServices.GetRequiredService<ISender>();
        var userId = await sender.Send(new FindTrustedSignInQuery(login.Email, login.Password, trustedDevice), http.RequestAborted).ConfigureAwait(false);
        if (userId is not { } id)
        {
            return null;
        }

        var signInManager = http.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
        var user = await signInManager.UserManager.FindByIdAsync(id.ToString("D")).ConfigureAwait(false);
        if (user is null)
        {
            return null;
        }

        signInManager.AuthenticationScheme = useCookies ? IdentityConstants.ApplicationScheme : IdentityConstants.BearerScheme;
        var persistent = IsTrue(http.Request.Query["useCookies"]) && !IsTrue(http.Request.Query["useSessionCookies"]);
        await signInManager.SignInAsync(user, persistent, "mfa").ConfigureAwait(false);
        return Results.Empty;
    }

    private static async ValueTask<object?> InvokeCoreAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var login = context.Arguments.OfType<LoginRequest>().FirstOrDefault();
        if (!IsLoginPost(http)
            || login is not { Email.Length: > 0, Password.Length: > 0 }
            || HasSecondFactorCode(login))
        {
            return await next(context).ConfigureAwait(false);
        }

        var useCookies = IsTrue(http.Request.Query["useCookies"]) || IsTrue(http.Request.Query["useSessionCookies"]);
        var trustedDevice = http.Request.Headers[TwoFactorChallengeController.TrustedDeviceHeader].ToString();
        var sender = http.RequestServices.GetRequiredService<ISender>();
        var challenge = await sender
            .Send(new BeginLoginChallengeCommand(login.Email, login.Password, useCookies, string.IsNullOrWhiteSpace(trustedDevice) ? null : trustedDevice), http.RequestAborted)
            .ConfigureAwait(false);
        return challenge is null
            ? await TrustedSignInAsync(http, login, trustedDevice, useCookies).ConfigureAwait(false)
                ?? await next(context).ConfigureAwait(false)
            : Results.Json(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["success"] = true,
                ["message"] = "Two-factor authentication required.",
                ["data"] = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["two_factor_required"] = true,
                    ["challenge_token"] = challenge.ChallengeToken,
                    ["methods"] = challenge.Methods,
                    ["expires_in"] = challenge.ExpiresIn,
                    ["token_mode"] = challenge.TokenMode,
                },
            });
    }
}
