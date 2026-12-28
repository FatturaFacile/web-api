// <copyright file="CatalogFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Builds the fields of the catalogs from the column they write.</summary>
public static class CatalogFields
{
    /// <summary>The pattern of a catalog code.</summary>
    public const string CodePattern = "^[A-Za-z0-9_.-]+$";

    /// <summary>The pattern of an amount.</summary>
    public const string AmountPattern = @"^\d{1,10}(\.\d{1,2})?$";

    /// <summary>A field bound to a column.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <typeparam name="TValue">The column type.</typeparam>
    /// <param name="name">The payload name.</param>
    /// <param name="kind">The value type.</param>
    /// <param name="selector">The column.</param>
    /// <returns>The field.</returns>
    public static CatalogField<T> Of<T, TValue>(string name, CatalogFieldKind kind, Expression<Func<T, TValue>> selector)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(selector);
        var value = Expression.Parameter(typeof(TValue), "value");
        var write = Expression.Lambda<Action<T, TValue>>(Expression.Assign(selector.Body, value), selector.Parameters[0], value).Compile();
        var read = selector.Compile();
        return new CatalogField<T>
        {
            Name = name,
            Kind = kind,
            Selector = selector,
            Read = entity => read(entity),
            Write = (entity, incoming) => write(entity, (TValue)incoming!),
            Column = columns => columns.Add(name, selector),
        };
    }

    /// <summary>A code, required, restricted to safe characters and unique in the company.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="selector">The column.</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <returns>The field.</returns>
    public static CatalogField<T> Code<T>(Expression<Func<T, string>> selector, int maxLength = 50) =>
        Of("code", CatalogFieldKind.Text, selector) with { Required = true, MaxLength = maxLength, Pattern = CodePattern, Unique = true };

    /// <summary>The name of an entry, required in every request.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="selector">The column.</param>
    /// <returns>The field.</returns>
    public static CatalogField<T> Name<T>(Expression<Func<T, string>> selector) =>
        Of("name", CatalogFieldKind.Text, selector) with { Required = true, MaxLength = 255 };

    /// <summary>A yes/no flag.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="name">The payload name.</param>
    /// <param name="selector">The column.</param>
    /// <returns>The field.</returns>
    public static CatalogField<T> Flag<T>(string name, Expression<Func<T, bool>> selector) => Of(name, CatalogFieldKind.Flag, selector);

    /// <summary>The display order.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="selector">The column.</param>
    /// <returns>The field.</returns>
    public static CatalogField<T> Order<T>(Expression<Func<T, int>> selector) =>
        Of("sort_order", CatalogFieldKind.WholeNumber, selector) with { Min = 0, Max = ushort.MaxValue };
}
