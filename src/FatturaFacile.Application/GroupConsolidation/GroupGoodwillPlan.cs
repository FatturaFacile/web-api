// <copyright file="GroupGoodwillPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The schedule of the first consolidation difference of an entity.</summary>
public sealed record GroupGoodwillPlan
{
    /// <summary>Gets goodwill, badwill or none.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the initial difference.</summary>
    public required decimal InitialDifference { get; init; }

    /// <summary>Gets the step-up.</summary>
    public required decimal FairValueStepUp { get; init; }

    /// <summary>Gets the years.</summary>
    public required IReadOnlyList<GroupGoodwillRow> Rows { get; init; }
}
