// <copyright file="ImpersonationGuardMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Errors;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Keeps an impersonation inside its limits: only the company it was opened in, no changes outside a company context and
/// nothing on the sign-in routes, where a lasting credential could be created for the member. Signing out is always possible.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class ImpersonationGuardMiddleware(RequestDelegate next)
{
    /// <summary>The error code of a refused request.</summary>
    public const string Restricted = "impersonation_restricted";

    /// <summary>Refuses the request when the impersonation does not cover it.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="impersonation">The impersonation.</param>
    /// <param name="tenant">The active tenant.</param>
    /// <param name="writer">The problem writer.</param>
    /// <returns>A task that completes with the request.</returns>
    public Task InvokeAsync(HttpContext context, IImpersonationContext impersonation, ITenantProvider tenant, ProblemResponseWriter writer)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(impersonation);
        ArgumentNullException.ThrowIfNull(tenant);
        ArgumentNullException.ThrowIfNull(writer);
        return impersonation.ActorId is null || Allows(context, impersonation, tenant)
            ? next(context)
            : writer.WriteAsync(context, new ProblemDescriptor(StatusCodes.Status403Forbidden, Restricted, "This request is not available while impersonating."));
    }

    private static bool Allows(HttpContext context, IImpersonationContext impersonation, ITenantProvider tenant)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var safe = HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method) || HttpMethods.IsOptions(context.Request.Method);
        if (HttpMethods.IsPost(context.Request.Method) && path.EndsWith("/auth/logout", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Credentials and personal preferences belong to the person, not to the impersonated session.
        var credentials = Has(path, "/mobile/auth") || Has(path, "/manage/");
        var personalWrite = !safe && (Has(path, "/auth/") || Has(path, "/profile/") || Has(path, "/platform/notifications"));
        var withinCompany = context.GetEndpoint()?.Metadata.GetMetadata<RequireTenantContextAttribute>() is null
            ? safe
            : tenant.TenantId == impersonation.ImpersonatedTenantId;
        return !credentials && !personalWrite && withinCompany;
    }

    private static bool Has(string path, string segment) => path.Contains(segment, StringComparison.OrdinalIgnoreCase);
}
