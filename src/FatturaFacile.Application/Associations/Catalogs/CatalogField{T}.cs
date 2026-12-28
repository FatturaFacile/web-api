// <copyright file="CatalogField{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>A writable column of a catalog with its validation rules.</summary>
/// <typeparam name="T">The entity of the catalog.</typeparam>
public sealed record CatalogField<T>
{
    /// <summary>Gets the name of the field in the payload.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the value type.</summary>
    public required CatalogFieldKind Kind { get; init; }

    /// <summary>Gets the reader of the stored value.</summary>
    public required Func<T, object?> Read { get; init; }

    /// <summary>Gets the writer of the stored value.</summary>
    public required Action<T, object?> Write { get; init; }

    /// <summary>Gets the selector of the column, used by the grid and the uniqueness check.</summary>
    public required LambdaExpression Selector { get; init; }

    /// <summary>Gets the registration of the grid column.</summary>
    public required Action<GridColumnMap<T>> Column { get; init; }

    /// <summary>Gets a value indicating whether the field is required in every request.</summary>
    public bool Required { get; init; }

    /// <summary>Gets a value indicating whether the field is required when the entry is created.</summary>
    public bool RequiredOnCreate { get; init; }

    /// <summary>Gets a value indicating whether the field accepts null.</summary>
    public bool Nullable { get; init; }

    /// <summary>Gets the maximum length of a text or of each item of a list.</summary>
    public int? MaxLength { get; init; }

    /// <summary>Gets the smallest number accepted.</summary>
    public decimal? Min { get; init; }

    /// <summary>Gets the largest number accepted.</summary>
    public decimal? Max { get; init; }

    /// <summary>Gets a value indicating whether the number must be greater than <see cref="Min"/>.</summary>
    public bool AboveMin { get; init; }

    /// <summary>Gets the pattern a value, written as text, must match.</summary>
    public string? Pattern { get; init; }

    /// <summary>Gets the accepted texts.</summary>
    public IReadOnlyList<string>? Allowed { get; init; }

    /// <summary>Gets the record the identifier points at.</summary>
    public CatalogReference? Reference { get; init; }

    /// <summary>Gets a value indicating whether the value is unique among the live entries of the company.</summary>
    public bool Unique { get; init; }

    /// <summary>Gets the name of the field this date may not precede.</summary>
    public string? NotBefore { get; init; }

    /// <summary>Gets a value indicating whether the date must be later than <see cref="NotBefore"/>, not equal.</summary>
    public bool Later { get; init; }
}
