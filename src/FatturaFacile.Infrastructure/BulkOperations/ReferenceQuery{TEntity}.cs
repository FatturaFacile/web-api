// <copyright file="ReferenceQuery{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>The query of one table.</summary>
/// <typeparam name="TEntity">The entity of the table.</typeparam>
public sealed class ReferenceQuery<TEntity> : IReferenceQuery
    where TEntity : class
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> FindAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(ids);
        return QueryAsync(context, property, ids, excludeSelf, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountAsync(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(ids);
        return Holding(context, column, ids).CountAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> RepointAsync(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids, Guid replacement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(ids);
        return MoveAsync(context, column, ids, replacement, cancellationToken);
    }

    private static IQueryable<TEntity> Holding(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids)
    {
        // Every company and soft-deleted row of the tenant is included; the tenant restriction replaces the filters.
        var source = context.Set<TEntity>().IgnoreQueryFilters();
        var property = column.Property;
        var tenantId = column.TenantId;
        if (column.TenantNullable is { } nullableTenant)
        {
            source = nullableTenant
                ? source.Where(e => EF.Property<Guid?>(e, "TenantId") == tenantId)
                : source.Where(e => EF.Property<Guid>(e, "TenantId") == tenantId);
        }

        // The removed records themselves keep their values.
        if (column.PointsAtOwnType)
        {
            source = source.Where(e => !ids.Contains(EF.Property<Guid>(e, "Id")));
        }

        return column.Nullable
            ? source.Where(e => EF.Property<Guid?>(e, property) != null && ids.Contains(EF.Property<Guid?>(e, property)!.Value))
            : source.Where(e => ids.Contains(EF.Property<Guid>(e, property)));
    }

    private static async Task<int> MoveAsync(ApplicationDbContext context, ReferenceColumn column, IReadOnlyList<Guid> ids, Guid replacement, CancellationToken cancellationToken)
    {
        var property = column.Property;
        var source = Holding(context, column, ids);
        var moved = 0;
        if (column.PointsAtOwnType)
        {
            // The survivor cannot point at itself.
            if (column.Nullable)
            {
                moved += await source.Where(e => EF.Property<Guid>(e, "Id") == replacement)
                    .ExecuteUpdateAsync(s => s.SetProperty(e => EF.Property<Guid?>(e, property), (Guid?)null), cancellationToken)
                    .ConfigureAwait(false);
            }

            source = source.Where(e => EF.Property<Guid>(e, "Id") != replacement);
        }

        moved += column.Nullable
            ? await source.ExecuteUpdateAsync(s => s.SetProperty(e => EF.Property<Guid?>(e, property), (Guid?)replacement), cancellationToken).ConfigureAwait(false)
            : await source.ExecuteUpdateAsync(s => s.SetProperty(e => EF.Property<Guid>(e, property), replacement), cancellationToken).ConfigureAwait(false);
        return moved;
    }

    private static async Task<IReadOnlyList<Guid>> QueryAsync(ApplicationDbContext context, string property, IReadOnlyList<Guid> ids, bool excludeSelf, CancellationToken cancellationToken)
    {
        IQueryable<TEntity> source = context.Set<TEntity>();
        if (excludeSelf)
        {
            source = source.Where(e => !ids.Contains(EF.Property<Guid>(e, "Id")));
        }

        return await source
            .Select(e => EF.Property<Guid?>(e, property))
            .Where(v => v != null && ids.Contains(v.Value))
            .Select(v => v!.Value)
            .Distinct()
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
