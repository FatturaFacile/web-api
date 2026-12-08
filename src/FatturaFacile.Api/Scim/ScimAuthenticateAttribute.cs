// <copyright file="ScimAuthenticateAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Scim;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FatturaFacile.Api.Scim;

/// <summary>
/// Authenticates a SCIM request with the tenant bearer token (not a user session): the token selects the tenant, which
/// is then the active tenant of the request. Everything else answers 401 in the SCIM error format.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class ScimAuthenticateAttribute : Attribute, IAsyncAuthorizationFilter
{
    /// <inheritdoc/>
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return AuthenticateAsync(context);
    }

    private static ContentResult Refusal(int status, string detail) => new()
    {
        StatusCode = status,
        ContentType = ScimWire.ContentType,
        Content = JsonSerializer.Serialize(ScimWire.Error(status, detail)),
    };

    private static string? BearerOf(HttpRequest request) =>
        AuthenticationHeaderValue.TryParse(request.Headers.Authorization, out var header)
        && string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            ? header.Parameter
            : null;

    private static async Task AuthenticateAsync(AuthorizationFilterContext context)
    {
        var services = context.HttpContext.RequestServices;
        var principal = await services.GetRequiredService<ISender>()
            .Send(new AuthenticateScimTokenCommand(BearerOf(context.HttpContext.Request)), context.HttpContext.RequestAborted)
            .ConfigureAwait(false);
        if (principal is null)
        {
            context.HttpContext.Response.Headers.WWWAuthenticate = "Bearer";
            context.Result = Refusal(StatusCodes.Status401Unauthorized, "The SCIM bearer token is missing, invalid, expired or revoked.");
            return;
        }

        if (!principal.IsTenantActive)
        {
            context.Result = Refusal(StatusCodes.Status403Forbidden, "The organization is not active.");
            return;
        }

        services.GetRequiredService<ITenantProvider>().SetTenant(principal.TenantId);
        services.GetRequiredService<ScimRequestContext>().TokenId = principal.TokenId;
    }
}
