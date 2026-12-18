// <copyright file="ShiftSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Where a planned shift came from.</summary>
public static class ShiftSources
{
    /// <summary>The planner placed the shift by hand.</summary>
    public const string Manual = "manual";

    /// <summary>A generation from a shift sequence created the shift.</summary>
    public const string Sequence = "sequence";

    /// <summary>A generation applied an exception of the plan.</summary>
    public const string Exception = "exception";

    /// <summary>The shift mirrors a published roster of the shift planning module.</summary>
    public const string Roster = "roster";
}
