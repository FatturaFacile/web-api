// <copyright file="PosFiscalImmutabilityInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>Refuses to change or delete the fiscal records of the till: Z reports, payments and completed sales.</summary>
public sealed class PosFiscalImmutabilityInterceptor : SaveChangesInterceptor
{
    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Guard(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc/>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Guard(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static bool IsFrozen(EntityEntry entry) => entry.Entity switch
    {
        PosZReport or PosPaymentLine => true,
        PosOrder => PosOrderStatuses.IsSettled((string)entry.Property(nameof(PosOrder.Status)).OriginalValue!),
        _ => false,
    };

    private static void Guard(DbContext? context)
    {
        if (context?.ChangeTracker.Entries().Any(e => e.State is EntityState.Modified or EntityState.Deleted && IsFrozen(e)) == true)
        {
            throw new ConflictException("pos_fiscal_record_immutable", "A completed sale or Z report cannot be changed.");
        }
    }
}
