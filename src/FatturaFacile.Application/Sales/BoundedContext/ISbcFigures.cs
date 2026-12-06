// <copyright file="ISbcFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// Reads the counts, sums and averages the customer 360 summary and the pipeline overview report. The records are the ones of
/// the active tenant; the host implements the aggregation (decimals are summed in memory so every database provider agrees).
/// </summary>
public interface ISbcFigures
{
    /// <summary>
    /// Counts the records that match a predicate.
    /// </summary>
    /// <typeparam name="TEntity">The record type.</typeparam>
    /// <param name="predicate">The predicate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of records.</returns>
    public Task<int> CountAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        where TEntity : class;

    /// <summary>
    /// Sums an amount over the records that match a predicate.
    /// </summary>
    /// <typeparam name="TEntity">The record type.</typeparam>
    /// <param name="predicate">The predicate.</param>
    /// <param name="amount">The amount to sum.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sum, rounded to cents; zero without records.</returns>
    public Task<decimal> SumAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, decimal>> amount, CancellationToken cancellationToken)
        where TEntity : class;

    /// <summary>
    /// Averages a score over the records that match a predicate.
    /// </summary>
    /// <typeparam name="TEntity">The record type.</typeparam>
    /// <param name="predicate">The predicate.</param>
    /// <param name="score">The score to average.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The average, rounded to two decimals; zero without records.</returns>
    public Task<decimal> AverageAsync<TEntity>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, int>> score, CancellationToken cancellationToken)
        where TEntity : class;
}
