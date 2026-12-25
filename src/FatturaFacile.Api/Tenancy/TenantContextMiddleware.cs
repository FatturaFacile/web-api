// <copyright file="TenantContextMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Security;
using FatturaFacile.Application.Platform.Access;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Tenancy;

/// <summary>
/// Resolves the tenant context of authenticated requests to endpoints marked with
/// <see cref="RequireTenantContextAttribute"/> (Laravel "IdentifyTenant", "EnsureCompanyAccess" and active branch
/// parity). The resolver scopes the tenant, company and branch providers; failures surface as problem responses
/// through the exception handler. Anonymous requests pass through and are rejected by authorization.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class TenantContextMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Determines whether the endpoint is listed among the routes that read-only roles may call with unsafe methods.
    /// </summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="options">The tenancy settings.</param>
    /// <returns><see langword="true"/> when the endpoint name is listed.</returns>
    public static bool IsReadOnlySafeRoute(Endpoint endpoint, TenancyOptions options)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(options);
        var name = endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName
            ?? endpoint.Metadata.GetMetadata<IRouteNameMetadata>()?.RouteName;
        return name is not null
            && (string.Equals(name, Realtime.RealtimeHubSettings.EndpointName, StringComparison.Ordinal) || options.ReadOnlySafeRoutes.Contains(name, StringComparer.Ordinal));
    }

    /// <summary>
    /// Resolves the tenant context when required.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="resolver">The tenant context resolver.</param>
    /// <param name="currentUser">The current user.</param>
    /// <param name="tenancy">The tenancy settings.</param>
    /// <returns>A task that completes when the request is processed.</returns>
    public Task InvokeAsync(HttpContext context, ITenantContextResolver resolver, HttpCurrentUserService currentUser, IOptions<TenancyOptions> tenancy)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(resolver);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(tenancy);
        return InvokeCoreAsync(context, resolver, currentUser, tenancy.Value);
    }

    private async Task InvokeCoreAsync(HttpContext context, ITenantContextResolver resolver, HttpCurrentUserService currentUser, TenancyOptions tenancy)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<RequireTenantContextAttribute>() is not null && currentUser.UserId is { } userId)
        {
            var request = context.Request;
            var tenantContext = await resolver.ResolveAsync(
                new TenantContextRequest
                {
                    UserId = userId,
                    UserIsActive = currentUser.IsActive,
                    Method = request.Method,
                    RequestedTenantId = TenantContextHeaders.Read(request, TenantContextHeaders.TenantId, TenantContextHeaders.TenantIdQuery),
                    DeclaredUserId = TenantContextHeaders.Read(request, TenantContextHeaders.UserId, TenantContextHeaders.UserIdQuery),
                    RequestedCompanyId = TenantContextHeaders.Read(request, TenantContextHeaders.CompanyId, TenantContextHeaders.CompanyIdQuery),
                    RequestedBranchId = TenantContextHeaders.Read(request, TenantContextHeaders.ActiveBranchId, TenantContextHeaders.BranchIdQuery)
                        ?? TenantContextHeaders.Read(request, TenantContextHeaders.BranchId, TenantContextHeaders.BranchIdQuery),
                    IsReadOnlySafeRoute = IsReadOnlySafeRoute(endpoint, tenancy),
                },
                context.RequestAborted).ConfigureAwait(false);
            context.Features.Set(tenantContext);
        }

        await next(context).ConfigureAwait(false);
    }
}
