// <copyright file="AuditableEntityInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps the audit columns of <see cref="IAuditableEntity"/> rows and turns the deletion of <see cref="ISoftDeletable"/>
/// rows into a logical delete ("deleted_at", "deleted_by"). <see cref="IAnonymousRecord"/> rows are never stamped.
/// </summary>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class AuditableEntityInterceptor(ICurrentUserService currentUser, IDateTimeProvider clock) : SaveChangesInterceptor
{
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
    /// Applies the stamps to the pending changes of a context.
    /// </summary>
    /// <param name="context">The context being saved.</param>
    public void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = clock.UtcNow;
        var user = currentUser.UserId;

        foreach (var entry in context.ChangeTracker.Entries().ToList())
        {
            if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable deletable)
            {
                entry.State = EntityState.Modified;
                deletable.MarkDeleted(now, user);
            }

            if (entry.State == EntityState.Modified && entry.Entity is IOptimisticallyLocked)
            {
                var version = entry.Property(nameof(IOptimisticallyLocked.LockVersion));
                version.CurrentValue = (int)version.OriginalValue! + 1;
            }

            if (entry.Entity is not IAuditableEntity auditable || entry.Entity is IAnonymousRecord)
            {
                continue;
            }

            if (entry.State == EntityState.Added)
            {
                auditable.StampCreated(now, user);
            }
            else if (entry.State == EntityState.Modified)
            {
                auditable.StampUpdated(now, user);
            }
        }
    }
}
