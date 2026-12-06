// <copyright file="ISbcListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Sales.BoundedContext;

/// <summary>
/// The listing rules of a sales bounded context record type: the grid columns and the order.
/// </summary>
/// <typeparam name="TEntity">The record type.</typeparam>
public interface ISbcListing<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static abstract GridColumnMap<TEntity> Columns { get; }

    /// <summary>
    /// Orders the records of a listing.
    /// </summary>
    /// <param name="query">The records.</param>
    /// <returns>The ordered records.</returns>
    public static abstract IOrderedQueryable<TEntity> Order(IQueryable<TEntity> query);
}
