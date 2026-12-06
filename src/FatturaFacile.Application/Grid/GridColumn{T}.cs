// <copyright file="GridColumn{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// A column a grid can filter, search, sort, group and list the values of, bound to a translatable selector.
/// </summary>
/// <typeparam name="T">The row type.</typeparam>
public sealed class GridColumn<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GridColumn{T}"/> class.
    /// </summary>
    /// <param name="name">The column name used in the query string.</param>
    /// <param name="selector">The selector of the column value.</param>
    /// <param name="valuesLoader">Loads the distinct values of the column (with counts) from a query.</param>
    /// <exception cref="ArgumentException">The selector does not take exactly one parameter of the row type.</exception>
    public GridColumn(
        string name,
        LambdaExpression selector,
        Func<IQueryable<T>, IQueryExecutor, CancellationToken, Task<IReadOnlyList<GridValue>>> valuesLoader)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(selector);
        ArgumentNullException.ThrowIfNull(valuesLoader);
        if (selector.Parameters.Count != 1 || selector.Parameters[0].Type != typeof(T))
        {
            throw new ArgumentException("The selector must take exactly one parameter of the row type.", nameof(selector));
        }

        Name = name;
        Selector = selector;
        LoadValues = valuesLoader;
    }

    /// <summary>
    /// Gets the column name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the selector of the column value.
    /// </summary>
    public LambdaExpression Selector { get; }

    /// <summary>
    /// Gets the loader of the distinct values of the column.
    /// </summary>
    public Func<IQueryable<T>, IQueryExecutor, CancellationToken, Task<IReadOnlyList<GridValue>>> LoadValues { get; }

    /// <summary>
    /// Gets the CLR type of the column value (possibly nullable).
    /// </summary>
    public Type ValueType => Selector.ReturnType;

    /// <summary>
    /// Gets the CLR type of the column value without the nullable wrapper.
    /// </summary>
    public Type UnderlyingType => Nullable.GetUnderlyingType(ValueType) ?? ValueType;

    /// <summary>
    /// Gets a value indicating whether the value can be null.
    /// </summary>
    public bool IsNullable => !ValueType.IsValueType || Nullable.GetUnderlyingType(ValueType) is not null;

    /// <summary>
    /// Gets a value indicating whether the column is text.
    /// </summary>
    public bool IsText => ValueType == typeof(string);
}
