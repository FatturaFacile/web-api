// <copyright file="PosFiscalImmutabilityInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FatturaFacile.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Refuses to change or delete the fiscal records of the till: Z reports, payments and completed sales. A completed sale
/// can only be linked, once, to the invoice issued for it.
/// </summary>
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
        PosOrder => PosOrderStatuses.IsSettled((string)entry.Property(nameof(PosOrder.Status)).OriginalValue!) && !IsInvoiceLink(entry),
        _ => false,
    };

    private static bool IsInvoiceLink(EntityEntry entry) =>
        entry.State == EntityState.Modified
        && LinksFirstInvoice(entry)
        && entry.Properties
            .Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
            .All(IsPartOfTheLink);

    private static bool LinksFirstInvoice(EntityEntry entry)
    {
        var link = entry.Property(nameof(PosOrder.LinkedInvoiceId));
        return link.OriginalValue is null
            && link.CurrentValue is not null
            && Equals(entry.Property(nameof(PosOrder.Status)).CurrentValue, PosOrderStatuses.Invoiced);
    }

    private static bool IsPartOfTheLink(PropertyEntry property) => property.Metadata.Name switch
    {
        nameof(PosOrder.LinkedInvoiceId) or nameof(PosOrder.Status) or nameof(PosOrder.UpdatedAt) or nameof(PosOrder.UpdatedBy) => true,
        nameof(PosOrder.CustomerId) => property.OriginalValue is null,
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
