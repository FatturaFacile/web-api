// <copyright file="ProblemAuthorizationResultHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace FatturaFacile.Api.Authorization;

/// <summary>
/// Renders authorization failures as problem responses instead of redirects or empty bodies: 401 "unauthenticated"
/// for anonymous requests, 403 "module_access_denied" (with module and access) or "permission_denied" otherwise.
/// </summary>
public sealed class ProblemAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    /// <summary>
    /// The code of an anonymous request to a protected endpoint.
    /// </summary>
    public const string Unauthenticated = "unauthenticated";

    /// <summary>
    /// Builds the problem of a failed authorization.
    /// </summary>
    /// <param name="result">The authorization result.</param>
    /// <returns>The problem.</returns>
    public static ProblemDescriptor Describe(PolicyAuthorizationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (result.Challenged)
        {
            return new ProblemDescriptor(StatusCodes.Status401Unauthorized, Unauthenticated, "Unauthenticated.");
        }

        var denied = result.AuthorizationFailure?.FailureReasons.OfType<ModuleAccessFailureReason>().FirstOrDefault();
        if (denied is not null)
        {
            var access = denied.Requirement.Access == ModuleAccessLevel.Write ? "write" : "read";
            return new ProblemDescriptor(StatusCodes.Status403Forbidden, AccessCodes.ModuleAccessDenied, $"Your role does not allow {access} access to the {denied.Requirement.Module} module.")
            {
                Parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["module"] = denied.Requirement.Module,
                    ["access"] = access,
                },
            };
        }

        return new ProblemDescriptor(StatusCodes.Status403Forbidden, ForbiddenAccessException.PermissionDenied, "This action is unauthorized.");
    }

    /// <inheritdoc/>
    public Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(authorizeResult);
        if (authorizeResult.Succeeded)
        {
            return next(context);
        }

        var writer = context.RequestServices.GetRequiredService<ProblemResponseWriter>();
        return writer.WriteAsync(context, Describe(authorizeResult));
    }
}
