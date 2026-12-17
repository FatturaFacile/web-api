// <copyright file="MpsIds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The schedule identifier lists of the release requests.</summary>
public static class MpsIds
{
    /// <summary>Tells whether a list holds at most 500 distinct identifiers.</summary>
    /// <param name="ids">The list.</param>
    /// <returns>True when valid.</returns>
    public static bool Valid(IReadOnlyList<string>? ids) =>
        ids is null || (ids.Count <= 500 && ids.All(v => Guid.TryParse(v, out _)) && ids.Distinct(StringComparer.OrdinalIgnoreCase).Take(ids.Count + 1).Count() == ids.Count);

    /// <summary>Parses a validated list.</summary>
    /// <param name="ids">The list.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<Guid> Parse(IReadOnlyList<string>? ids) => [.. (ids ?? []).Select(Guid.Parse)];
}
