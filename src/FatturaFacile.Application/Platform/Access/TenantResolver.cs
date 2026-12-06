// <copyright file="TenantResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Default <see cref="ITenantResolver"/>, ported from Laravel "App\Http\Middleware\IdentifyTenant".
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="users">The identity store.</param>
/// <param name="options">The tenancy settings.</param>
public sealed class TenantResolver(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IOptions<TenancyOptions> options) : ITenantResolver
{
    /// <inheritdoc/>
    public Task<(Tenant Tenant, TenantMembership Membership)> ResolveAsync(TenantContextRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(request, cancellationToken);
    }

    private static Guid ParseTenantId(string requestedTenant) =>
        Guid.TryParse(requestedTenant, out var parsed)
            ? parsed
            : throw new EntityNotFoundException(AccessCodes.TenantNotFound, "The tenant was not found.", RequestContextValues.Parameter("tenant_id", requestedTenant));

    private static void EnsureOperable(Tenant currentTenant, TenantMembership currentMembership, TenantContextRequest context, TenancyOptions settings)
    {
        if (!currentTenant.IsAccessible)
        {
            throw new ForbiddenAccessException(AccessCodes.TenantSuspended, "The tenant is suspended.");
        }

        var writes = !RequestMethods.IsSafe(context.Method);
        if (currentTenant.IsMaintenance && writes)
        {
            throw new ServiceUnavailableException(AccessCodes.TenantMaintenance, "The tenant is in maintenance. Retry later.")
            {
                RetryAfterSeconds = settings.MaintenanceRetryAfterSeconds,
            };
        }

        if (writes && !context.IsReadOnlySafeRoute && settings.ReadOnlyRoles.Contains(currentMembership.Role, StringComparer.Ordinal))
        {
            throw new ForbiddenAccessException(AccessCodes.ReadOnlyAccess, "Your role has read-only access.");
        }
    }

    private async Task<(Tenant Tenant, TenantMembership Membership)> ResolveCoreAsync(TenantContextRequest context, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!context.UserIsActive)
        {
            throw new ForbiddenAccessException(AccessCodes.AccountDisabled, "This account is disabled.");
        }

        var requestedTenant = RequestContextValues.NormalizeNullish(context.RequestedTenantId);
        var declaredUser = RequestContextValues.NormalizeNullish(context.DeclaredUserId);
        if (settings.RequireRequestContext && (requestedTenant is null || declaredUser is null))
        {
            throw new BadRequestException(AccessCodes.MissingRequestContext, "The tenant and user headers are required.");
        }

        if (declaredUser is not null && (!Guid.TryParse(declaredUser, out var declaredId) || declaredId != context.UserId))
        {
            throw new ForbiddenAccessException(AccessCodes.UserMismatch, "The declared user does not match the authenticated user.");
        }

        var active = await memberships
            .ListAsync(m => m.UserId == context.UserId && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);

        var tenantId = requestedTenant is null
            ? await FallbackTenantAsync(context.UserId, active, cancellationToken).ConfigureAwait(false)
            : ParseTenantId(requestedTenant);

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AccessCodes.TenantNotFound, "The tenant was not found.", RequestContextValues.Parameter("tenant_id", tenantId));

        var membership = active.FirstOrDefault(m => m.TenantId == tenant.Id)
            ?? throw new ForbiddenAccessException(AccessCodes.TenantAccessDenied, "You do not belong to this tenant.");

        EnsureOperable(tenant, membership, context, settings);
        return (tenant, membership);
    }

    private async Task<Guid> FallbackTenantAsync(Guid userId, IReadOnlyList<TenantMembership> active, CancellationToken cancellationToken)
    {
        var user = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        if (user?.PreferredTenantId is { } preferred && active.Any(m => m.TenantId == preferred))
        {
            return preferred;
        }

        var first = active.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).FirstOrDefault();
        return first?.TenantId ?? throw new BadRequestException(AccessCodes.MissingTenantContext, "No tenant is selected.");
    }
}
