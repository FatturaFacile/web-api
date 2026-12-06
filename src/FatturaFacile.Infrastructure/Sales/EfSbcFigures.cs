// <copyright file="EfSbcFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Sales.BoundedContext;
using FatturaFacile.Domain.Sales.BoundedContext;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Sales;

/// <summary>
/// <see cref="ISbcFigures"/> over the context: the tenant and soft-delete query filters keep the figures to the active tenant,
/// and the amounts are summed in memory because SQLite cannot aggregate decimals.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfSbcFigures(ApplicationDbContext context) : ISbcFigures
{
    /// <inheritdoc/>
    public Task<int> CountAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return context.Set<TEntity>().AsNoTracking().CountAsync(predicate, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<decimal> SumAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, decimal>> amount, CancellationToken cancellationToken)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(amount);
        return SumCoreAsync(predicate, amount, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<decimal> AverageAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, int>> score, CancellationToken cancellationToken)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(score);
        return AverageCoreAsync(predicate, score, cancellationToken);
    }

    private async Task<decimal> SumCoreAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, decimal>> amount, CancellationToken cancellationToken)
        where TEntity : class
    {
        var values = await context.Set<TEntity>().AsNoTracking().Where(predicate).Select(amount).ToListAsync(cancellationToken).ConfigureAwait(false);
        return SbcMoney.ToCents(values.Sum());
    }

    private async Task<decimal> AverageCoreAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, int>> score, CancellationToken cancellationToken)
        where TEntity : class
    {
        var values = await context.Set<TEntity>().AsNoTracking().Where(predicate).Select(score).ToListAsync(cancellationToken).ConfigureAwait(false);
        return values.Count == 0 ? 0m : SbcMoney.Round((decimal)values.Sum(v => (long)v) / values.Count, 2);
    }
}
