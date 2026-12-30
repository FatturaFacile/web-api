// <copyright file="TenantStampingInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>
/// The write side of the tenant and company isolation (Laravel "TenantScope" creating/updating/deleting and
/// "BelongsToCompany" creating).
/// </summary>
/// <remarks>
/// On insert the active tenant is stamped on tenant entities without one; a global record (no tenant) can be created
/// only by a global scope or, for <see cref="IGlobalRecordEntity"/>, by a platform administrator without active
/// tenant; an <see cref="ITenantlessRecordEntity"/> may be created without tenant by anyone, and stays hidden from every
/// tenant; a record of another tenant cannot be created. On update and delete, global records are read-only for
/// tenant users and the tenant of a record cannot change. The active company is stamped on company entities without
/// one, and the default branch of the request on new branch documents without one.
/// </remarks>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="companyBranchProvider">The company scope.</param>
/// <param name="currentUser">The caller.</param>
public sealed class TenantStampingInterceptor(
    ITenantProvider tenantProvider,
    ICompanyBranchProvider companyBranchProvider,
    ICurrentUserService currentUser) : SaveChangesInterceptor
{
    private bool IsPrivileged => tenantProvider.IsGlobalScope || currentUser.IsPlatformAdmin;

    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Apply(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc/>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Apply(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>
    /// Applies the rules to the pending changes of a context.
    /// </summary>
    /// <param name="context">The context being saved.</param>
    /// <exception cref="ForbiddenAccessException">A change breaks the tenant isolation.</exception>
    public void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ITenantEntity>().ToList())
        {
            if (entry.State == EntityState.Added)
            {
                StampTenant(entry.Entity);
            }
            else if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                GuardExisting(entry);
            }
        }

        if (companyBranchProvider.ActiveCompanyId is { } activeCompany)
        {
            foreach (var entry in context.ChangeTracker.Entries<ICompanyEntity>().Where(e => e.State == EntityState.Added && e.Entity.CompanyId is null))
            {
                entry.Entity.AssignCompany(activeCompany);
            }
        }

        // A new document without branch is filed under the branch the user works in.
        if (companyBranchProvider.Branches.DefaultBranchId is { } branch)
        {
            foreach (var entry in context.ChangeTracker.Entries<IBranchDocument>().Where(e => e.State == EntityState.Added && e.Entity.BranchId is null))
            {
                entry.Entity.AssignBranch(branch);
            }
        }
    }

    private void StampTenant(ITenantEntity entity)
    {
        if (tenantProvider.IsGlobalScope)
        {
            return;
        }

        var active = tenantProvider.TenantId;
        if (entity.TenantId is null)
        {
            if (active is not null)
            {
                entity.AssignTenant(active);
            }
            else if (entity is not ITenantlessRecordEntity && !(entity is IGlobalRecordEntity && currentUser.IsPlatformAdmin))
            {
                throw new ForbiddenAccessException("tenant_context_required", "A tenant is required to create this record.");
            }
        }
        else if (active is not null && entity.TenantId != active && !currentUser.IsPlatformAdmin)
        {
            throw new ForbiddenAccessException("cross_tenant_write", "A record of another tenant cannot be created.");
        }
    }

    private void GuardExisting(EntityEntry<ITenantEntity> entry)
    {
        var tenantProperty = entry.Property(nameof(ITenantEntity.TenantId));
        var original = (Guid?)tenantProperty.OriginalValue;
        var explicitTenant = tenantProvider.TenantId is not null;

        if (original is null && explicitTenant && !IsPrivileged)
        {
            throw new ForbiddenAccessException("global_record_read_only", "Global records are read-only.");
        }

        if (tenantProperty.IsModified && original != entry.Entity.TenantId && !IsPrivileged)
        {
            throw new ForbiddenAccessException("tenant_change_forbidden", "The tenant of a record cannot be changed.");
        }
    }
}
