// <copyright file="AuthenticationAuditFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Siem;

/// <summary>
/// Endpoint filter of the Identity group: records sign-ins, failures and token refreshes, and refuses to refresh the
/// tokens of a revoked session.
/// </summary>
public sealed class AuthenticationAuditFilter : IEndpointFilter
{
    /// <inheritdoc/>
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        return context.Arguments.OfType<LoginRequest>().FirstOrDefault() is { } login
            ? LoginAsync(context, next, login)
            : OtherAsync(context, next);
    }

    private static ValueTask<object?> OtherAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next) =>
        context.Arguments.OfType<RefreshRequest>().FirstOrDefault() is { } refresh ? RefreshAsync(context, next, refresh) : next(context);

    private static object? Unwrap(object? result) => result is INestedHttpResult nested ? nested.Result : result;

    private static async ValueTask<object?> LoginAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next, LoginRequest login)
    {
        var result = await next(context).ConfigureAwait(false);
        var secondFactor = !string.IsNullOrEmpty(login.TwoFactorCode) || !string.IsNullOrEmpty(login.TwoFactorRecoveryCode);
        var eventType = Unwrap(result) switch
        {
            EmptyHttpResult => AccessEventTypes.LoginSuccess,
            ProblemHttpResult { StatusCode: StatusCodes.Status401Unauthorized } => secondFactor ? AccessEventTypes.MfaChallengeFailed : AccessEventTypes.LoginFailed,
            _ => null,
        };
        if (eventType is not null)
        {
            var http = context.HttpContext;
            await http.RequestServices.GetRequiredService<AuthenticationAuditor>()
                .RecordAsync(eventType, (null, login.Email), secondFactor ? "two_factor" : "password", http.RequestAborted)
                .ConfigureAwait(false);
        }

        return result;
    }

    private static async ValueTask<object?> RefreshAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next, RefreshRequest refresh)
    {
        var http = context.HttpContext;
        var principal = http.RequestServices.GetRequiredService<IOptionsMonitor<BearerTokenOptions>>()
            .Get(IdentityConstants.BearerScheme).RefreshTokenProtector.Unprotect(refresh.RefreshToken)?.Principal;
        if (Guid.TryParse(principal?.FindFirstValue(FatturaFacileClaimTypes.SessionId), CultureInfo.InvariantCulture, out var sessionId))
        {
            var session = await http.RequestServices.GetRequiredService<IRepository<UserSession>>().GetByIdAsync(sessionId, http.RequestAborted).ConfigureAwait(false);
            if (session is { IsRevoked: true })
            {
                return TypedResults.Unauthorized();
            }
        }

        var result = await next(context).ConfigureAwait(false);
        if (Unwrap(result) is SignInHttpResult && Guid.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture, out var userId))
        {
            await http.RequestServices.GetRequiredService<AuthenticationAuditor>()
                .RecordAsync(AccessEventTypes.TokenRefreshed, (userId, null), "refresh_token", http.RequestAborted)
                .ConfigureAwait(false);
        }

        return result;
    }
}
