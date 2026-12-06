// <copyright file="UuidV7Interceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Guarantees a UUIDv7 key on every inserted <see cref="IEntity"/> (Laravel "HasUuidV7" on "creating") and refuses
/// any change of the key of an existing row.
/// </summary>
public sealed class UuidV7Interceptor : SaveChangesInterceptor
{
    /// <summary>
    /// Assigns the missing keys and checks the immutability of the existing ones.
    /// </summary>
    /// <param name="context">The context being saved.</param>
    /// <exception cref="InvalidOperationException">The key of an existing entity was changed.</exception>
    public static void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<IEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.EnsureIdentity();
            }
            else if (entry.State == EntityState.Modified && entry.Property(nameof(IEntity.Id)).IsModified)
            {
                throw new InvalidOperationException("The identifier of an existing entity cannot be changed.");
            }
        }
    }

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
}
