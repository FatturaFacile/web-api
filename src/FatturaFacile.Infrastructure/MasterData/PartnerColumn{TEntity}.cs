// <copyright file="PartnerColumn{TEntity}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Reflection;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.MasterData;

/// <summary>
/// The typed access to a partner column. History tables keep naming the archived partner, and a row whose unique value
/// the survivor already holds stays with it.
/// </summary>
/// <typeparam name="TEntity">The entity.</typeparam>
/// <param name="entity">The entity type.</param>
/// <param name="property">The property.</param>
public sealed class PartnerColumn<TEntity>(IEntityType entity, IProperty property) : PartnerColumn(entity, property)
    where TEntity : class
{
    private static readonly string[] HistoryMarkers = ["audit", "history", "snapshot", "_log"];

    private static readonly MethodInfo PropertyMethod = typeof(EF).GetMethod(nameof(EF.Property))!;

    /// <inheritdoc/>
    public override Task<IReadOnlyDictionary<Guid, int>> CountAsync(ApplicationDbContext context, IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(ids);
        return CountCoreAsync(context, ids, cancellationToken);
    }

    /// <inheritdoc/>
    public override Task<(int Moved, int Retained)> MoveAsync(ApplicationDbContext context, Guid from, Guid to, PartnerRepointRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        return MoveCoreAsync(context, from, to, request, cancellationToken);
    }

    private static Expression<Func<TEntity, bool>> Holds(IProperty target, object? value)
    {
        var row = Expression.Parameter(typeof(TEntity), "e");
        var read = Expression.Call(PropertyMethod.MakeGenericMethod(target.ClrType), row, Expression.Constant(target.Name));
        return Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(read, Expression.Constant(value, target.ClrType)), row);
    }

    private async Task<IReadOnlyDictionary<Guid, int>> CountCoreAsync(ApplicationDbContext context, IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, int>();
        foreach (var id in ids)
        {
            var count = await Matching(context, id).CountAsync(cancellationToken).ConfigureAwait(false);
            if (count > 0)
            {
                result[id] = count;
            }
        }

        return result;
    }

    private async Task<(int Moved, int Retained)> MoveCoreAsync(ApplicationDbContext context, Guid from, Guid to, PartnerRepointRequest request, CancellationToken cancellationToken)
    {
        var rows = await Matching(context, from).ToListAsync(cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return (0, 0);
        }

        if (request.AllowedCompanyIds is { } allowed
            && rows.OfType<ICompanyEntity>().Any(r => r.CompanyId is { } company && !allowed.Contains(company)))
        {
            throw MdmErrors.OutsideCompanyScope();
        }

        if (IsFrozen())
        {
            return (0, rows.Count);
        }

        var moved = 0;
        foreach (var row in rows)
        {
            if (await CollidesAsync(context, row, to, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            context.Entry(row).Property(Property.Name).CurrentValue = to;
            moved++;
        }

        return (moved, rows.Count - moved);
    }

    private bool IsFrozen()
    {
        var immutable = Property.IsKey() || Property.GetAfterSaveBehavior() != PropertySaveBehavior.Save;
        return immutable || HistoryMarkers.Any(m => Table.Contains(m, StringComparison.OrdinalIgnoreCase));
    }

    private IQueryable<TEntity> Matching(ApplicationDbContext context, Guid id)
    {
        var query = context.Set<TEntity>().IgnoreQueryFilters().Where(Holds(Property, id));
        var tenant = Entity.FindProperty(nameof(ITenantEntity.TenantId));
        if (tenant is null)
        {
            return query;
        }

        // Both the optional and the required tenant column are narrowed: the query filters are off for this query.
        object? current = tenant.ClrType == typeof(Guid?) ? context.CurrentTenantId : context.CurrentTenantId.GetValueOrDefault();
        return query.Where(Holds(tenant, current));
    }

    private async Task<bool> CollidesAsync(ApplicationDbContext context, TEntity row, Guid to, CancellationToken cancellationToken)
    {
        foreach (var index in Property.GetContainingIndexes().Where(i => i.IsUnique))
        {
            var values = index.Properties.OfType<IProperty>()
                .Select(p => (Property: p, Value: p == Property ? to : context.Entry(row).Property(p.Name).CurrentValue))
                .ToList();
            if (values.Exists(v => v.Value is null))
            {
                continue;
            }

            var query = values.Aggregate(context.Set<TEntity>().IgnoreQueryFilters(), (current, v) => current.Where(Holds(v.Property, v.Value)));
            if (await query.AnyAsync(cancellationToken).ConfigureAwait(false))
            {
                return true;
            }
        }

        return false;
    }
}
