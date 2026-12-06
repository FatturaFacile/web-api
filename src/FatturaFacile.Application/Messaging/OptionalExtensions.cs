// <copyright file="OptionalExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// Helpers of <see cref="Optional{T}"/>.
/// </summary>
public static class OptionalExtensions
{
    /// <summary>
    /// Determines whether an optional string was supplied with a non-blank value (Laravel "filled").
    /// </summary>
    /// <param name="value">The optional string.</param>
    /// <returns><see langword="true"/> when supplied and not blank.</returns>
    public static bool IsFilled(this Optional<string?> value) => value.HasValue && !string.IsNullOrWhiteSpace(value.Value);
}
