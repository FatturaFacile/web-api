// <copyright file="Optional{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// A value that may be absent, distinct from <see langword="null"/>: partial updates (Laravel "sometimes" rules) change
/// only the fields the client sent, and an explicit <see langword="null"/> clears a field.
/// </summary>
/// <typeparam name="T">The value type.</typeparam>
public readonly record struct Optional<T>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Optional{T}"/> struct with a supplied value; the default instance
    /// is the absent value.
    /// </summary>
    /// <param name="value">The value, possibly <see langword="null"/>.</param>
    public Optional(T value)
    {
        HasValue = true;
        Value = value;
    }

    /// <summary>
    /// Gets a value indicating whether a value was supplied.
    /// </summary>
    public bool HasValue { get; }

    /// <summary>
    /// Gets the supplied value; the default value when <see cref="HasValue"/> is <see langword="false"/>.
    /// </summary>
    public T Value { get; }

    /// <summary>
    /// Returns the supplied value, or a fallback when absent.
    /// </summary>
    /// <param name="fallback">The fallback.</param>
    /// <returns>The value or the fallback.</returns>
    public T Or(T fallback) => HasValue ? Value : fallback;
}
