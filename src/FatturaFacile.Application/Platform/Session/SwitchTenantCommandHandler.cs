// <copyright file="SwitchTenantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// Handles <see cref="SwitchTenantCommand"/>: an unknown tenant is a validation error (422), a tenant the caller does
/// not belong to is refused (403), a suspended tenant too.
/// </summary>
/// <param name="currentUser">The caller.</param>
/// <param name="users">The identity store.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="tenantProvider">The tenant of the operation.</param>
public sealed class SwitchTenantCommandHandler(
    ICurrentUserService currentUser,
    IUserDirectory users,
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider) : IRequestHandler<SwitchTenantCommand, SwitchTenantResult?>
{
    /// <inheritdoc/>
    public Task<SwitchTenantResult?> Handle(SwitchTenantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.TenantId, cancellationToken);
    }

    private async Task<SwitchTenantResult?> HandleCoreAsync(Guid? tenantId, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        if (tenantId is null)
        {
            await users.SetPreferredTenantAsync(userId, tenantId: null, cancellationToken).ConfigureAwait(false);
            tenantProvider.SetTenant(tenantId: null);
            return null;
        }

        var tenant = await tenants.GetByIdAsync(tenantId.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("tenant_id", "The selected tenant id is invalid.");

        var found = await memberships
            .ListAsync(m => m.UserId == userId && m.TenantId == tenant.Id && m.SuspendedAt == null, cancellationToken)
            .ConfigureAwait(false);
        var membership = found.Count > 0
            ? found[0]
            : throw new ForbiddenAccessException(AccessCodes.TenantAccessDenied, "You do not belong to this tenant.");

        if (!tenant.IsAccessible)
        {
            throw new ForbiddenAccessException(AccessCodes.TenantSuspended, "The tenant is suspended.");
        }

        await users.SetPreferredTenantAsync(userId, tenant.Id, cancellationToken).ConfigureAwait(false);
        tenantProvider.SetTenant(tenant.Id);
        return new SwitchTenantResult(tenant.Id, tenant.Name, tenant.Country, membership.Role);
    }
}
