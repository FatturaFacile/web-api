// <copyright file="BreachStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The lifecycle states of a data breach incident.
/// </summary>
public static class BreachStatuses
{
    /// <summary>
    /// The incident is being investigated.
    /// </summary>
    public const string Investigating = "investigating";

    /// <summary>
    /// The incident is contained.
    /// </summary>
    public const string Contained = "contained";

    /// <summary>
    /// The authority is notified.
    /// </summary>
    public const string NotifiedAuthority = "notified_authority";

    /// <summary>
    /// The data subjects are notified.
    /// </summary>
    public const string NotifiedSubjects = "notified_subjects";

    /// <summary>
    /// The incident is closed.
    /// </summary>
    public const string Closed = "closed";

    /// <summary>
    /// Gets every value.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Investigating, Contained, NotifiedAuthority, NotifiedSubjects, Closed];

    /// <summary>
    /// Determines whether a value is one of the known values.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
