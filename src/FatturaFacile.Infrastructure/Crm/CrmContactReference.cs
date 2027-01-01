// <copyright file="CrmContactReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// One column that refers to a contact, and what a contact merge does with it. Only the rows of the current tenant are
/// read or changed; a row of a company outside the scope of the user is counted but not changed.
/// </summary>
public sealed class CrmContactReference
{
    private readonly Func<ApplicationDbContext, Guid, Guid, CancellationToken, Task<(int Moved, int Retained)>> _apply;

    private CrmContactReference(Type entity, string column, Func<ApplicationDbContext, Guid, Guid, CancellationToken, Task<(int Moved, int Retained)>> apply)
    {
        Entity = entity;
        Property = column;
        _apply = apply;
    }

    /// <summary>Gets the entity that holds the reference.</summary>
    public Type Entity { get; }

    /// <summary>Gets the name of the property that holds the contact identifier.</summary>
    public string Property { get; }

    /// <summary>A record that follows the remaining contact, always or while <paramref name="when"/> holds.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <typeparam name="TKey">The type of the column.</typeparam>
    /// <param name="column">The column.</param>
    /// <param name="when">The rows that are still open (drafts); the others are retained.</param>
    /// <returns>The reference.</returns>
    public static CrmContactReference Move<TEntity, TKey>(Expression<Func<TEntity, TKey>> column, Expression<Func<TEntity, bool>>? when = null)
        where TEntity : class
    {
        var movable = when ?? (_ => true);
        return Create(column, (_, _) => movable);
    }

    /// <summary>A record of which the remaining contact may hold only one: it moves when there is none yet.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <typeparam name="TKey">The type of the column.</typeparam>
    /// <param name="column">The column.</param>
    /// <param name="free">Given the records and the remaining contact, the rows that do not collide.</param>
    /// <returns>The reference.</returns>
    public static CrmContactReference MoveIfFree<TEntity, TKey>(
        Expression<Func<TEntity, TKey>> column,
        Func<IQueryable<TEntity>, Guid, Expression<Func<TEntity, bool>>> free)
        where TEntity : class => Create(column, free);

    /// <summary>A record that is evidence (issued, posted, signed, sent, audit or privacy): it is never rewritten.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <typeparam name="TKey">The type of the column.</typeparam>
    /// <param name="column">The column.</param>
    /// <returns>The reference.</returns>
    public static CrmContactReference Keep<TEntity, TKey>(Expression<Func<TEntity, TKey>> column)
        where TEntity : class => Create(column, movable: null);

    /// <summary>Applies the merge to this column.</summary>
    /// <param name="context">The database context.</param>
    /// <param name="from">The contact given up.</param>
    /// <param name="to">The contact that remains.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows moved and the rows that still refer to the contact given up.</returns>
    public Task<(int Moved, int Retained)> ApplyAsync(ApplicationDbContext context, Guid from, Guid to, CancellationToken cancellationToken) =>
        _apply(context, from, to, cancellationToken);

    private static CrmContactReference Create<TEntity, TKey>(
        Expression<Func<TEntity, TKey>> column,
        Func<IQueryable<TEntity>, Guid, Expression<Func<TEntity, bool>>>? movable)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(column);
        var name = ((MemberExpression)column.Body).Member.Name;
        return new CrmContactReference(typeof(TEntity), name, (context, from, to, cancellationToken) => RunAsync(context, column, movable, from, to, cancellationToken));
    }

    private static async Task<(int Moved, int Retained)> RunAsync<TEntity, TKey>(
        ApplicationDbContext context,
        Expression<Func<TEntity, TKey>> column,
        Func<IQueryable<TEntity>, Guid, Expression<Func<TEntity, bool>>>? movable,
        Guid from,
        Guid to,
        CancellationToken cancellationToken)
        where TEntity : class
    {
        // Without a tenant the predicate below would match the global rows.
        var tenant = context.CurrentTenantId ?? throw new InvalidOperationException("A contact merge needs an active tenant.");
        var source = Expression.Field(Expression.Constant(new StrongBox<TKey>((TKey)(object)from)), nameof(StrongBox<TKey>.Value));
        var refers = Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(column.Body, source), column.Parameters);
        var set = context.Set<TEntity>();
        var rows = set.Where(e => EF.Property<Guid?>(e, "TenantId") == tenant).Where(refers);
        var total = await rows
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete, QueryFilterNames.Company])
            .CountAsync(cancellationToken)
            .ConfigureAwait(false);
        if (total == 0 || movable is null)
        {
            return (0, total);
        }

        var target = (TKey)(object)to;
        var moved = await rows
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(movable(set, to))
            .ExecuteUpdateAsync(s => s.SetProperty(column, target), cancellationToken)
            .ConfigureAwait(false);
        return (moved, total - moved);
    }
}
