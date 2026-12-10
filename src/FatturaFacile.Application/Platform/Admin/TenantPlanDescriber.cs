// <copyright file="TenantPlanDescriber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Describes the plan of a company: effective limits (the override of the tenant wins over the plan) and their usage.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="directory">The platform directory.</param>
/// <param name="clock">The clock.</param>
public sealed class TenantPlanDescriber(
    IRepository<TenantMembership> memberships,
    IPlatformAdminDirectory directory,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Describes the plan of a company.
    /// </summary>
    /// <param name="tenant">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan description.</returns>
    public Task<TenantPlanDto> DescribeAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        return DescribeCoreAsync(tenant, cancellationToken);
    }

    private async Task<TenantPlanDto> DescribeCoreAsync(Tenant tenant, CancellationToken cancellationToken)
    {
        var plan = AdminAccessCatalog.FindPlan(tenant.PlanCode);
        var active = await memberships.CountAsync(m => m.TenantId == tenant.Id && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var pending = await directory.CountPendingInvitationsAsync(tenant.Id, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        return new TenantPlanDto
        {
            PlanCode = tenant.PlanCode,
            Plans = AdminAccessCatalog.Plans,
            MaxUsers = tenant.MaxUsers ?? plan?.MaxUsers,
            ActiveUsers = active,
            PendingInvitations = pending,
            MaxCustomRoles = tenant.MaxCustomRoles ?? plan?.MaxCustomRoles,
            CustomRoles = 0,
        };
    }
}
