// <copyright file="EfWorkflowPeopleDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Workflows;

/// <summary>The members of the current tenant.</summary>
/// <param name="context">The database context.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="members">The member accounts.</param>
public sealed class EfWorkflowPeopleDirectory(ApplicationDbContext context, ITenantProvider tenant, IMemberDirectory members) : IWorkflowPeopleDirectory
{
    /// <inheritdoc/>
    public Task<string?> RoleOfAsync(Guid userId, CancellationToken cancellationToken) =>
        Memberships().Where(m => m.UserId == userId).Select(m => m.Role).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<Guid>> MembersWithRoleAsync(string role, CancellationToken cancellationToken) =>
        await Memberships().Where(m => m.Role == role).Select(m => m.UserId).ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public Task<Guid?> ManagerOfAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var employees = context.Set<Employee>().AsNoTracking().Where(e => e.TenantId == tenantId);
        return (
                from employee in employees
                join manager in employees on employee.ManagerId equals (Guid?)manager.Id
                where employee.UserId == userId && manager.UserId != null
                select manager.UserId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return NamesCoreAsync(userIds, cancellationToken);
    }

    /// <summary>Memberships carry no query filter: the tenant is narrowed here.</summary>
    /// <returns>The active memberships of the tenant.</returns>
    private IQueryable<TenantMembership> Memberships()
    {
        var tenantId = tenant.TenantId;
        return context.Set<TenantMembership>().AsNoTracking().Where(m => m.TenantId == tenantId && m.SuspendedAt == null);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var accounts = await members.ListAsync(userIds, cancellationToken).ConfigureAwait(false);
        return accounts.ToDictionary(a => a.Id, a => a.Name);
    }
}
