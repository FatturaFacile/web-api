// <copyright file="ChildcareAccessGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// The areas of the module, narrower than the module access (Laravel "ChildcarePolicy"): care for educators and
/// management, records for management only, billing for management and the accountant.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The active company.</param>
public sealed class ChildcareAccessGate(IRepository<TenantMembership> memberships, ICurrentUserService currentUser, ITenantProvider tenants)
{
    private static readonly string[] CareRoles = [TenantRoles.Owner, TenantRoles.Admin, "childcare_manager", "educator"];

    private static readonly string[] RecordRoles = [TenantRoles.Owner, TenantRoles.Admin, "childcare_manager"];

    private static readonly string[] BillingRoles = [TenantRoles.Owner, TenantRoles.Admin, "childcare_manager", TenantRoles.Accountant];

    /// <summary>Requires access to daily care data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireCareAsync(CancellationToken cancellationToken) => RequireAsync(CareRoles, "childcare.care", cancellationToken);

    /// <summary>Requires access to the master data.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireRecordsAsync(CancellationToken cancellationToken) => RequireAsync(RecordRoles, "childcare.records", cancellationToken);

    /// <summary>Requires access to fees and bills.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RequireBillingAsync(CancellationToken cancellationToken) => RequireAsync(BillingRoles, "childcare.billing", cancellationToken);

    private async Task RequireAsync(string[] roles, string permission, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is { } userId && tenants.TenantId is { } tenantId)
        {
            var found = await memberships
                .ListAsync(m => m.UserId == userId && m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
                .ConfigureAwait(false);
            if (found.Count > 0
                && (roles.Contains(found[0].Role, StringComparer.Ordinal)
                    || found[0].Permissions.Contains(permission, StringComparer.Ordinal)
                    || found[0].Permissions.Contains(TenantRoles.Wildcard, StringComparer.Ordinal)))
            {
                return;
            }
        }

        throw ChildcareErrors.CapabilityForbidden();
    }
}
