// <copyright file="ApiKeyAuthorizationFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Integrations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Integrations;

/// <summary>
/// Reads the key from "Authorization: Bearer" or "X-Api-Key", then applies, in this order, authentication (401), tenant
/// maintenance for unsafe methods (503), the rate limits (429) and the scope (403). It runs before model binding.
/// </summary>
/// <param name="scope">The required scope.</param>
/// <param name="authenticator">The authenticator.</param>
/// <param name="limiter">The rate limiter.</param>
/// <param name="problems">The problem writer.</param>
public sealed class ApiKeyAuthorizationFilter(string scope, ApiKeyAuthenticator authenticator, ApiKeyRateLimiter limiter, ProblemResponseWriter problems)
    : IAsyncAuthorizationFilter
{
    private const string Bearer = "Bearer ";

    /// <inheritdoc/>
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return AuthorizeAsync(context);
    }

    private static string? Token(HttpRequest request)
    {
        var authorization = request.Headers.Authorization.ToString();
        return authorization.StartsWith(Bearer, StringComparison.OrdinalIgnoreCase)
            ? authorization[Bearer.Length..].Trim()
            : request.Headers["X-Api-Key"].ToString();
    }

    private async Task AuthorizeAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        var key = await authenticator.AuthenticateAsync(Token(http.Request), http.RequestAborted).ConfigureAwait(false);
        if (key is null)
        {
            await RefuseAsync(context, new ProblemDescriptor(StatusCodes.Status401Unauthorized, "api_key_invalid", "The API key is missing, revoked or expired.")).ConfigureAwait(false);
            return;
        }

        if (key.IsTenantInMaintenance && !RequestMethods.IsSafe(http.Request.Method))
        {
            await RefuseAsync(context, new ProblemDescriptor(StatusCodes.Status503ServiceUnavailable, "api_tenant_maintenance", "The account is under maintenance: changes are not accepted.")).ConfigureAwait(false);
            return;
        }

        var decision = limiter.Acquire(key.KeyId, key.TenantId);
        http.Response.Headers["X-RateLimit-Limit"] = decision.Limit.ToString(CultureInfo.InvariantCulture);
        http.Response.Headers["X-RateLimit-Remaining"] = decision.Remaining.ToString(CultureInfo.InvariantCulture);
        if (!decision.IsAllowed)
        {
            var problem = new ProblemDescriptor(StatusCodes.Status429TooManyRequests, "too_many_requests", "Too many requests. Retry later.")
            {
                RetryAfterSeconds = decision.RetryAfterSeconds,
            };
            await RefuseAsync(context, problem).ConfigureAwait(false);
            return;
        }

        if (!ApiKeyScopes.Grants(key.Scopes, scope))
        {
            await RefuseAsync(context, new ProblemDescriptor(StatusCodes.Status403Forbidden, "api_key_scope_missing", "This API key does not have the required scope.")).ConfigureAwait(false);
        }
    }

    private async Task RefuseAsync(AuthorizationFilterContext context, ProblemDescriptor problem)
    {
        await problems.WriteAsync(context.HttpContext, problem).ConfigureAwait(false);
        context.Result = new EmptyResult();
    }
}
