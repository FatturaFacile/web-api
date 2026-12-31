// <copyright file="ApiDocumentationHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Documentation;

/// <summary>
/// Lets everybody read the documentation where authentication is off; otherwise only platform administrators and the
/// configured addresses.
/// </summary>
/// <param name="settings">The documentation settings.</param>
/// <param name="environment">The host environment.</param>
public sealed class ApiDocumentationHandler(IOptions<ApiDocumentationSettings> settings, IHostEnvironment environment)
    : AuthorizationHandler<ApiDocumentationRequirement>
{
    /// <inheritdoc/>
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ApiDocumentationRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requirement);
        if (!(settings.Value.RequireAuthentication ?? environment.IsProduction()) || IsReader(context.User))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }

    private bool IsReader(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        if (string.Equals(user.FindFirstValue(FatturaFacileClaimTypes.IsPlatformAdmin), "true", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var email = user.FindFirstValue(ClaimTypes.Email);
        return !string.IsNullOrEmpty(email)
            && settings.Value.AllowedEmails.Any(allowed => string.Equals(allowed.Trim(), email, StringComparison.OrdinalIgnoreCase));
    }
}
