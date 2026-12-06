// <copyright file="DsarRequestTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The kinds of data subject access request.
/// </summary>
public static class DsarRequestTypes
{
    /// <summary>
    /// Access and portability of the data.
    /// </summary>
    public const string AccessPortability = "access_portability";

    /// <summary>
    /// Rectification of the data.
    /// </summary>
    public const string Rectification = "rectification";

    /// <summary>
    /// Erasure, the right to be forgotten.
    /// </summary>
    public const string Erasure = "erasure";

    /// <summary>
    /// Restriction of the processing.
    /// </summary>
    public const string Restriction = "restriction";

    /// <summary>
    /// Objection to the processing.
    /// </summary>
    public const string Objection = "objection";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [AccessPortability, Rectification, Erasure, Restriction, Objection];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
